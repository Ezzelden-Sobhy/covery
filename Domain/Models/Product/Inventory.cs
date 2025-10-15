namespace Domain.Models.Product
{
    public class Inventory
    {
        public int? StockQuantity { get; set; }
        public int? MinimumStockQty { get; set; }
        public int? MinimumCartQty { get; set; }
        public int? MaximumCartQty { get; set; }
        public int? NotifyForQtyBelow { get; set; }
        public bool NotReturnable { get; set; }

    }
}
