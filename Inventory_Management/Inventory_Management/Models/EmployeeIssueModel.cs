namespace Inventory_Management.Models
{
    public class EmployeeIssueModel
    {
        public int AssignmentId { get; set; }
        public int AssetId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime IssueDate { get; set; }
        public string HandOverCondition { get; set; }
    }
}
