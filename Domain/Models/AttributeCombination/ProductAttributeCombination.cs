using Domain.Models.Base;
using Domain.Models.Cart;
using Domain.Models.Warehouse;

namespace Domain.Models.AttributeCombination
{
    public class ProductAttributeCombination : EntityBase<int>
    {
        public int ProductId { get; set; }
        public Domain.Models.Product.Product Product { get; set; }
        
        public int? VariantId { get; set; }
        
        public string? SKU { get; set; }
        public string? Description { get; set; }

        public string? CombinationValuesNames { get; set; }
        public ICollection<ProductAttributeCombinationValue>? CombinationValues { get; set; }
        public decimal Price { get; set; }
        public bool Published { get; set; }

        public ICollection<WarehouseStock>? WarehouseStock { get; set; }
        public ICollection<CartItem>?  CartItems { get; set; }

    }
}
