
using Google.Cloud.Firestore;
using LeaveManagement.Models;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;

namespace LeaveManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly FirestoreService _fire;
        public DashboardController(FirestoreService fire) => _fire = fire;

        public async Task<IActionResult> Index()
        {
            var role = Request.Cookies["role"];
            var name = Request.Cookies["name"];

            ViewBag.Role = role;
            ViewBag.Name = name;

            // SUPERVISOR: See all pending leave requests from leave_requests
            if (role?.Equals("Supervisor", StringComparison.OrdinalIgnoreCase) == true)
            {
                var snaps = await _fire.LeaveRequests.GetSnapshotAsync();
                ViewBag.LeaveRequests = snaps.Documents;
                ViewBag.Leaves = new List<DocumentSnapshot>(); // Empty for supervisor
            }
            // HOD: See requests that supervisors have processed (from leaves collection with status pending)
            else if (role?.Equals("HOD", StringComparison.OrdinalIgnoreCase) == true)
            {
                // Get requests from leaves collection that are pending HOD approval
                var leavesQuery = _fire.Leaves.WhereEqualTo("status", "pending");
                var leavesSnap = await leavesQuery.GetSnapshotAsync();

                ViewBag.Leaves = leavesSnap.Documents;
                ViewBag.LeaveRequests = new List<DocumentSnapshot>(); // Empty for HOD

               // Console.WriteLine($"HOD found {leavesSnap.Documents.Count} documents in leaves collection");
            }

            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Update(string id, string status, string feedback = "")
        {
            try
            {
                Console.WriteLine($"=== UPDATE METHOD CALLED ===");
                Console.WriteLine($"ID: {id}, Status: {status}");
                Console.WriteLine($"Role: {Request.Cookies["role"]}");
                Console.WriteLine($"Name: {Request.Cookies["name"]}");

                foreach (var key in Request.Form.Keys)
                {
                    Console.WriteLine($"Form[{key}] = {Request.Form[key]}");
                }

                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(status))
                {
                    Console.WriteLine("ERROR: ID or status is empty");
                    TempData["ErrorMessage"] = "ID and status are required";
                    return RedirectToAction("Index");
                }

                // Validate status
                var validStatuses = new[] { "approved", "rejected" };
                if (!validStatuses.Contains(status.ToLower()))
                {
                    TempData["ErrorMessage"] = "Invalid status. Only 'Approved' or 'Rejected' are allowed.";
                    return RedirectToAction("Index");
                }

                var userRole = Request.Cookies["role"] ?? "Unknown";
                var currentTimestamp = Timestamp.GetCurrentTimestamp();

                Console.WriteLine($"User Role: {userRole}");

                // SUPERVISOR LOGIC
                if (userRole.Equals("Supervisor", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Processing as SUPERVISOR");

                    var doc = _fire.LeaveRequests.Document(id);
                    var snap = await doc.GetSnapshotAsync();

                    if (!snap.Exists)
                    {
                        Console.WriteLine($"Document {id} not found in leave_requests");
                        TempData["ErrorMessage"] = "Leave request not found";
                        return RedirectToAction("Index");
                    }

                    Console.WriteLine($"Found in leave_requests");

                    var requestData = snap.ToDictionary();

                    // Create copy in leaves collection with status as "pending"
                    var leavesData = new Dictionary<string, object>(requestData)
                    {
                        ["status"] = "pending", // Keep as pending for HOD review
                        ["supervisorAction"] = status.ToLower() == "approved" ? "recommended" : "not recommended",
                        ["supervisorProcessedBy"] = Request.Cookies["name"] ?? "Unknown",
                        ["supervisorProcessedAt"] = currentTimestamp,
                        ["originalRequestId"] = id,
                        //["supervisorReviewDate"] = currentTimestamp,
                        ["currentReviewLevel"] = "hod" // Move to HOD for final approval
                    };

                    // Create copy in leaves collection
                    await _fire.Leaves.Document().SetAsync(leavesData);
                    Console.WriteLine("Created document in leaves collection");


                    // Determine supervisor action and status
                    var supervisorAction = status.ToLower() == "approved" ? "recommended" : "not recommended";
                    var supervisorStatus = status.ToLower() == "approved" ? "Supervisor recommended" : "Supervisor not recommended";

                    // Step 1: Update the current document status in leave_requests collection
                    await doc.UpdateAsync(new Dictionary<string, object>
                    {
                        ["status"] = supervisorStatus,
                        ["supervisorAction"] = supervisorAction,
                        ["supervisorProcessedBy"] = Request.Cookies["name"] ?? "Unknown",
                        ["supervisorProcessedAt"] = currentTimestamp,
                        ["updatedDate"] = currentTimestamp
                    });
                    Console.WriteLine($"Updated status in leave_requests to: {supervisorStatus}");

                    // Delete the original request from LeaveRequests collection
                    //await doc.DeleteAsync();
                    //Console.WriteLine("Deleted document from leave_requests collection");

                    // Set success message
                    if (status.ToLower() == "approved")
                    {
                        TempData["SuccessMessage"] = "Leave request recommended! Sent to HOD for final approval.";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Leave request not recommended! Sent to HOD for review.";
                    }
                    //TempData["SuccessMessage"] = status.ToLower() == "approved"
                    //? "Leave request recommended! Sent to HOD for final approval."
                    //: "Leave request not recommended! Sent to HOD for review.";
                }
                // HOD LOGIC
                else if (userRole.Equals("HOD", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Processing as HOD");

                    // HOD works with leaves collection
                    var leavesDoc = _fire.Leaves.Document(id);
                    var leavesSnap = await leavesDoc.GetSnapshotAsync();

                    if (!leavesSnap.Exists)
                    {
                        Console.WriteLine($"Document {id} not found in leaves collection");
                        TempData["ErrorMessage"] = "Leave request not found in leaves collection";
                        return RedirectToAction("Index");
                    }

                    Console.WriteLine($"Found in leaves collection");

                    var requestData = leavesSnap.ToDictionary();

                    // Get the original request ID to update leave_requests collection
                    var originalRequestId = requestData.ContainsKey("originalRequestId")
                        ? requestData["originalRequestId"].ToString()
                        : null;

                    // Determine final status
                    var finalStatus = status.ToLower() == "approved" ? "Approved" : "Rejected";

                    // Step 1: Update the original request in leave_requests collection
                    if (!string.IsNullOrEmpty(originalRequestId))
                    {
                        try
                        {
                            var originalDoc = _fire.LeaveRequests.Document(originalRequestId);

                            var updateData = new Dictionary<string, object>
                            {
                                ["status"] = finalStatus,
                                ["hodAction"] = finalStatus.ToLower(),
                                ["hodProcessedBy"] = Request.Cookies["name"] ?? "Unknown",
                                ["hodProcessedAt"] = currentTimestamp,
                                ["finalDecisionDate"] = currentTimestamp,
                                ["updatedDate"] = currentTimestamp
                            };

                            //Add feedback if provided
                            if (!string.IsNullOrEmpty(feedback))
                            {
                                updateData["hodFeedback"] = feedback;
                            }

                            await originalDoc.UpdateAsync(updateData);

                            Console.WriteLine($"Updated original request in leave_requests to: {finalStatus}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Warning: Could not update original request: {ex.Message}");
                            // Continue with the process even if original update fails
                        }
                    }

                    // Create copy in leaveHistory collection with final status
                    var historyData = new Dictionary<string, object>(requestData)
                    {
                        ["status"] = finalStatus,
                        ["processedBy"] = Request.Cookies["name"] ?? "Unknown",
                        ["processedByRole"] = userRole,
                        ["processedAt"] = currentTimestamp,
                        ["originalRequestId"] = id,
                        ["decisionDate"] = currentTimestamp,
                        ["finalStatus"] = finalStatus
                    };

                    // Add feedback to history if provided
                    if (!string.IsNullOrEmpty(feedback))
                    {
                        historyData["hodFeedback"] = feedback;
                    }

                    // Create copy in leaveHistory collection
                    await _fire.LeaveHistory.Document().SetAsync(historyData);
                    Console.WriteLine("Created document in leaveHistory collection");

                    // Delete the original request from LEAVES collection
                    await leavesDoc.DeleteAsync();
                    Console.WriteLine("Deleted document from leaves collection");

                    // Set success message
                    TempData["SuccessMessage"] = $"Leave request {finalStatus.ToLower()} successfully!";
                }

                Console.WriteLine("Redirecting to Index");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in Update: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = $"Error processing request: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Details(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["ErrorMessage"] = "No request ID provided";
                    return RedirectToAction("Index");
                }

                Console.WriteLine($"=== Looking for document with ID: {id} ===");

                var userRole = Request.Cookies["role"] ?? "Unknown";
                Dictionary<string, object> data = null;
                string collectionName = "";

                // SUPERVISOR: Look in leave_requests
                if (userRole.Equals("Supervisor", StringComparison.OrdinalIgnoreCase))
                {
                    var doc = _fire.LeaveRequests.Document(id);
                    var snap = await doc.GetSnapshotAsync();

                    if (snap.Exists)
                    {
                        data = snap.ToDictionary();
                        collectionName = "leave_requests";
                    }
                }
                // HOD: Look in leaves collection
                else if (userRole.Equals("HOD", StringComparison.OrdinalIgnoreCase))
                {
                    // Try to find by document ID first
                    var doc = _fire.Leaves.Document(id);
                    var snap = await doc.GetSnapshotAsync();

                    if (snap.Exists)
                    {
                        data = snap.ToDictionary();
                        collectionName = "leaves";
                    }
                    //else
                    //{
                    //    // If not found by ID, try by originalRequestId
                    //    var leavesQuery = _fire.Leaves.WhereEqualTo("originalRequestId", id)
                    //                                 .WhereEqualTo("currentReviewLevel", "hod");
                    //    var leavesSnap = await leavesQuery.GetSnapshotAsync();

                    //    if (leavesSnap.Documents.Any())
                    //    {
                    //        data = leavesSnap.Documents.First().ToDictionary();
                    //        collectionName = "leaves";
                    //        id = leavesSnap.Documents.First().Id; // Update ID to the actual document ID
                    //    }
                    //}
                }

                if (data == null)
                {
                    TempData["ErrorMessage"] = "Leave request not found";
                    return RedirectToAction("Index");
                }

                Console.WriteLine($"Found document in {collectionName} collection");

                // Pass all the data to the view
                ViewBag.LeaveRequest = data;
                ViewBag.RequestId = id;
                ViewBag.Role = userRole;
                ViewBag.Name = Request.Cookies["name"];
                ViewBag.CollectionSource = collectionName;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading details: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
