

namespace Application.ViewModels.Warehouse
{
    public class WarehouseStockDto
    {
        public int Id { get; set; }
        public int? OdooProductId { get; set; }
        public int? OdooVariantId { get; set; }
        public string? OdooSKU { get; set; }
        public string? ProductName { get; set; }
        public string? CombinationValuesNames { get; set; }
        public decimal Price { get; set; }

        public bool Published { get; set; }

        public int? ProductAttributeCombinationId { get; set; }
        public int? ProductId { get; set; }
        public int WarehouseId { get; set; }



        public int StockQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public int SavedQuantity { get; set; }
    }
}
