using Domain.Models.Base;
using System.ComponentModel;

namespace Domain.Models.ProductAttributes
{
    public class ProductAttributeMapping : EntityBase<int>
    {
        public int ProductId { get; set; }
        public  Domain.Models.Product.Product? Product { get; set; }


        public int ProductAttributeId { get; set; }
        public  ProductAttribute? ProductAttribute { get; set; }

        public AttributeType AttributeType { get; set; }

        [DisplayName("Include In Filter")]
        public bool IncludeInFilter { get; set; }

        public ICollection<ProductAttributeValue>? AttributeValues { get; set; }
    }
}
