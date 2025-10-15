using Domain.Models.Base;
using Domain.Models.ProductAttributes;

namespace Domain.Models.Order
{
    public class OrderItemAttribute : EntityBase<int>
    {
        public int OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }


        public int ProductAttributeMappingId { get; set; }
        public ProductAttributeMapping ProductAttributeMapping { get; set; }


        public int ProductAttributeValueId { get; set; }
        public ProductAttributeValue? ProductAttributeValue { get; set; }
    }
}
