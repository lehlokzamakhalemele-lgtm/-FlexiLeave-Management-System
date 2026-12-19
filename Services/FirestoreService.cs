using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace LeaveManagement.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;

        public FirestoreService(IConfiguration cfg)
        {
            var path = cfg["Firebase:CredentialPath"] ?? "firebase-service-account.json";
            // ensure environment variable points to the credentials file in output folder at runtime
            System.Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);
            _db = FirestoreDb.Create(cfg["Firebase:ProjectId"]);
        }

        public async Task<DocumentSnapshot?> GetUserAsync(string role, string uid)
        {
            var snap = await _db.Collection("users").Document(uid).GetSnapshotAsync();

            if (!snap.Exists)
                return null;

            // Verify the user has the correct role
            if (snap.TryGetValue<string>("role", out var userRole))
            {
                var expectedRole = role.Equals("HOD", StringComparison.OrdinalIgnoreCase) ? "hod" : "supervisor";
                return userRole.Equals(expectedRole, StringComparison.OrdinalIgnoreCase) ? snap : null;
            }

            return null;
        }

        // Alternative method if you want to search by email instead of UID
        public async Task<DocumentSnapshot?> GetUserByEmailAsync(string email, string expectedRole)
        {
            var query = _db.Collection("users")
                .WhereEqualTo("email", email)
                .WhereEqualTo("role", expectedRole.ToLower());

            var snapshot = await query.GetSnapshotAsync();
            return snapshot.Documents.FirstOrDefault();
        }

        // Method to get any user by UID (without role check)
        public async Task<DocumentSnapshot?> GetUserByIdAsync(string uid)
        {
            var snap = await _db.Collection("users").Document(uid).GetSnapshotAsync();
            return snap.Exists ? snap : null;
        }

        public CollectionReference LeaveRequests => _db.Collection("leave_requests");
        public CollectionReference LeaveHistory => _db.Collection("leaveHistory");
        public CollectionReference Leaves => _db.Collection("leaves");
        public CollectionReference Users => _db.Collection("users"); // Added users collection reference
    }
}