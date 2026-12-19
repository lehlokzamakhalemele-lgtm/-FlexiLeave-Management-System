using Microsoft.AspNetCore.Mvc;
using Google.Cloud.Firestore;
using LeaveManagement.Services;
using System.Diagnostics;

public class LeaveHistoryController : Controller
{
    private readonly FirestoreService _firestoreService;
    private readonly ILogger<LeaveHistoryController> _logger;

    public LeaveHistoryController(FirestoreService firestoreService, ILogger<LeaveHistoryController> logger)
    {
        _firestoreService = firestoreService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            // Debug: Check if service is available
            Debug.WriteLine("FirestoreService is available: " + (_firestoreService != null));

            // Get leave history from Firestore
            var snapshot = await _firestoreService.LeaveHistory.GetSnapshotAsync();
            var leaves = snapshot.Documents.ToList();

            // Debug information
            Debug.WriteLine($"Total documents found in 'leavehistory' collection: {leaves.Count}");

            if (leaves.Count == 0)
            {
                Debug.WriteLine("No documents found in leavehistory collection!");
            }
            else
            {
                Debug.WriteLine("Documents found. First document details:");
                var firstDoc = leaves.First();
                if (firstDoc.Exists)
                {
                    var data = firstDoc.ToDictionary();
                    Debug.WriteLine($"First document ID: {firstDoc.Id}");
                    Debug.WriteLine($"Fields in document: {string.Join(", ", data.Keys)}");
                    foreach (var field in data)
                    {
                        Debug.WriteLine($"  {field.Key}: {field.Value} (Type: {field.Value?.GetType().Name})");
                    }
                }
            }

            // Pass data to view
            ViewBag.Leaves = leaves;
            ViewBag.Role = "Supervisor";
            ViewBag.Name = User.Identity?.Name ?? "User";
            ViewBag.DebugInfo = $"Found {leaves.Count} documents";

            return View();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ERROR: {ex.Message}");
            Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

            _logger.LogError(ex, "Error loading leave history");
            ViewBag.Leaves = new List<DocumentSnapshot>();
            ViewBag.DebugInfo = $"Error: {ex.Message}";
            return View();
        }
    }
    // Add this to your LeaveHistoryController
    [HttpGet]
    public async Task<IActionResult> TestFirestore()
    {
        try
        {
            var snapshot = await _firestoreService.LeaveHistory.GetSnapshotAsync();
            var results = new List<object>();

            foreach (var doc in snapshot.Documents)
            {
                if (doc.Exists)
                {
                    var data = doc.ToDictionary();
                    results.Add(new
                    {
                        Id = doc.Id,
                        Data = data
                    });
                }
            }

            return Json(new
            {
                Success = true,
                DocumentCount = results.Count,
                Documents = results
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                Success = false,
                Error = ex.Message,
                StackTrace = ex.StackTrace
            });
        }
    }
}