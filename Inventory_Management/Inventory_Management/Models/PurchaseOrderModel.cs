namespace Inventory_Management.Models
{
    public class PurchaseOrderModel
    {
        public int OrderNumber { get; set; }
        public int VendorId { get; set; }
        public int TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
    }
}
