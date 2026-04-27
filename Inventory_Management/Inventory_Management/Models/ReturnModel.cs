namespace Inventory_Management.Models
{
    public class ReturnModel
    {
        public int ReturnId { get; set; }
        public int IssueID { get; set; }
        public IssuedItem IssuedItem { get; set; }
        public int EmployeeID { get; set; }
        public EmployeeModel Employee { get; set; }
        public Returntype ReturnType { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal RepaireCost { get; set; }
        public decimal DeductionAmount { get; set; } = 0;
        public string Status { get; set; }
        public string remarks { get; set; }
    }
}
