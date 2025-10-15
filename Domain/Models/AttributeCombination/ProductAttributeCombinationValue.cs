using Domain.Models.Base;
using Domain.Models.ProductAttributes;

namespace Domain.Models.AttributeCombination
{
    public class ProductAttributeCombinationValue : EntityBase<int>
    {
        public int ProductAttributeCombinationId { get; set; }
        public ProductAttributeCombination? ProductAttributeCombination { get; set; }

        public int ProductAttributeValueId { get; set; }
        public ProductAttributeValue? ProductAttributeValue { get; set; }
    }
}
