namespace Inventory_Management.Models
{
    public class PurchaseRequestModel
    {
        public int RequestId { get; set; }
        public int RequesterId { get; set; }
        public string Department { get; set; }
        public string ProductModel { get; set; }
        public string Quantity { get; set; }
        public string EstimatedCost { get; set; }
        public string Urgency { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
