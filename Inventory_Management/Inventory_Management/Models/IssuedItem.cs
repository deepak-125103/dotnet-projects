using System.Net.Http.Headers;

namespace Inventory_Management.Models
{
    public class IssuedItem
    {
        public int IssueID { get; set; }
        public int ProductID { get; set; }
        public ProductModel Product { get; set; }
        public int EmployeeID { get; set; }
        public EmployeeModel Employee { get; set; }
        public ICollection<ReturnModel> Returns { get; set; }
    }
}
