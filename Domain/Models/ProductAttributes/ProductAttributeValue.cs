using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.ProductAttributes
{
    public class ProductAttributeValue : EntityBase<int> , ILocalizedName
    {
        public int? ProductAttributeMappingId { get; set; }
        public  ProductAttributeMapping? ProductAttributeMapping { get; set; }

        public string EnName { get; set; }
        public string ArName { get; set; }

        [UIHint("Color")]
        [Display(Name = "Color")]
        public string? Color { get; set; }  
        public decimal Price { get; set; }
        public string? Picture { get; set; }
        
        public int? OdooProductAttributeValueId { get; set; }
        public int? OdooProductAttributeOdooValueId { get; set; }

        public bool IsPreSelected { get; set; }

        public bool UsePercentage { get; set; }

    }
}
