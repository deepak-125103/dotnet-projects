namespace Inventory_Management.Models
{
    public class EmployeeModel
    {
        public int  EmployeeID { get; set; }
        public string Name { get; set; }

        public ICollection<IssuedItem> IssuedItems { get; set; }
        public ICollection<ReturnModel> Returns { get; set; }
        public ICollection<PurchaseRequestModel> PurchaseRequests { get; set; }
    }
}
