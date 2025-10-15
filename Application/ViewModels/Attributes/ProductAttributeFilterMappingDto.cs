namespace Application.ViewModels.Attributes;

public class ProductAttributeFilterMappingDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ArName { get; set; }
    public string EnName { get; set; }
    public ICollection<ProductAttributeValueFilterDto>? AttributeValues { get; set; }
}