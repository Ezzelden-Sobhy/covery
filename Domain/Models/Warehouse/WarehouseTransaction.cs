using Domain.Models.Base;

namespace Domain.Models.Warehouse
{
    public class WarehouseTransaction : EntityBase<int>
    {
        public int WarehouseId { get; set; }
        public int? ProductId { get; set; }
        public int? ProductAttributeCombinationId { get; set; }
       
        public string? Message { get; set; }
    }
}
