using Domain.Models.ProductAttributes;

namespace Application.ViewModels.Attributes
{
    public class ProductAttributeMappingDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public AttributeType AttributeType { get; set; }
        public ICollection<ProductAttributeValueDto>? AttributeValues { get; set; }
    }
}
