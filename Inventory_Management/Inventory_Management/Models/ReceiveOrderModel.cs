namespace Inventory_Management.Models
{
    public class ReceiveOrderModel
    {
        public int Recipt { get; set; }
        public int OrderNumber { get; set; }
        public DateTime RecevedDate { get; set; }
        public string ConditionOnArrival { get; set; }
    }
}
