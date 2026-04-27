namespace Inventory_Management.Models
{
    public class Returntype
    {
        public int ReturnID { get; set; }

        public int IssueID { get; set; }   // FK
        public IssuedItem IssuedItem { get; set; }

        public int EmployeeID { get; set; } // FK
        public EmployeeModel Employee { get; set; }

        public Returntype ReturnType { get; set; }
    }
}