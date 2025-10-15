using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.ProductAttributes
{
    public class ProductAttribute : EntityBase<int>, ILocalizedName, ILocalizedDescription
    {
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string? EnDescription { get; set; }
        public string? ArDescription { get; set; }


        public int? OdooProductAttributeOdooId { get; set; }

        public ICollection<PredefinedProductAttributeValue>? PredefinedValues { get; set; }
        public ICollection<ProductAttributeMapping>? ProductAttributeMappings { get; set; }
    }


    public enum AttributeType
    {
        Size,
        [Display(Name = "Color Squares")] ColorSquares,
        [Display(Name = "Image Squares")] ImageSquares,
        Dropdown,
    }
}