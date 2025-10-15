namespace Application.ViewModels.Attributes
{
    public class ProductAttributeValueDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public string? Color { get; set; }    
        public decimal Price { get; set; }
        public bool IsPreSelected { get; set; }
        public int DisplayOrder { get; set; }

    }
}
