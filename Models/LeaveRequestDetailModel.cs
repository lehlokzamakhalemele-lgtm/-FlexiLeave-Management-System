namespace LeaveManagement.Models
{
    public class LeaveRequestDetailModel
    {
        public string RequestId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeId { get; set; }
        public string Position { get; set; }
        public string LeaveType { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string AttachmentUrl { get; set; }
        public string AttachmentName { get; set; }

        public static LeaveRequestDetailModel FromFirestore(Dictionary<string, object> data, string requestId)
        {
            return new LeaveRequestDetailModel
            {
                RequestId = requestId,
                EmployeeName = data.ContainsKey("firstName" + "lastName") ? data["firstName" + "lastName"]?.ToString() : "N/A",
                EmployeeId = data.ContainsKey("employeeId") ? data["employeeId"]?.ToString() : "N/A",
                Position = data.ContainsKey("position") ? data["position"]?.ToString() : "Employee",
                LeaveType = data.ContainsKey("leaveType") ? data["leaveType"]?.ToString() : "N/A",
                StartDate = data.ContainsKey("fromDate") ? data["fromDate"]?.ToString() : "N/A",
                EndDate = data.ContainsKey("toDate") ? data["toDate"]?.ToString() : "N/A",
                TotalDays = data.ContainsKey("totalDays") ? data["totalDays"]?.ToString() : "N/A",
                Reason = data.ContainsKey("reason") ? data["reason"]?.ToString() : "No reason provided",
                Status = data.ContainsKey("status") ? data["status"]?.ToString() : "Pending",
                AttachmentUrl = data.ContainsKey("documentUrl") ? data["documentUrl"]?.ToString() : null,
                AttachmentName = data.ContainsKey("documentName") ? data["documentName"]?.ToString() : "Download File"
            };
        }
    }
}
