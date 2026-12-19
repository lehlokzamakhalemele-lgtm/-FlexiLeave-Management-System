
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class LeaveRequestsController : Controller
    {
        private readonly FirestoreService _fire;
        private readonly NotificationService _notify;

        public LeaveRequestsController(FirestoreService fire, NotificationService notify)
        {
            _fire = fire;
            _notify = notify;
        }

        public async Task<IActionResult> Index()
        {
            var snaps = await _fire.LeaveRequests.GetSnapshotAsync();
            ViewBag.LeaveRequests = snaps.Documents;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string id, string status)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var doc = _fire.LeaveRequests.Document(id);
            await doc.UpdateAsync("status", status);
            await doc.UpdateAsync("updatedDate", Google.Cloud.Firestore.Timestamp.GetCurrentTimestamp());

            // send notification if user has fcm token in users collection (optional)
            var snap = await doc.GetSnapshotAsync();
            if (snap.Exists && snap.TryGetValue("employeeId", out string empId))
            {
                var userDoc = await _fire.GetUserAsync("supervisor", empId); // try supervisor collection first
                if (userDoc == null)
                    userDoc = await _fire.GetUserAsync("hod", empId); // then hod

                if (userDoc != null && userDoc.ContainsField("fcmToken"))
                {
                    var token = userDoc.GetValue<string>("fcmToken");
                    await _notify.SendPushAsync(token, $"Leave {status}", $"Your leave request was {status}."); 
                }
            }

            return RedirectToAction("Index");
        }
    }
}
