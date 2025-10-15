using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.ProductAttributes
{
    public class PredefinedProductAttributeValue : EntityBase<int>
    {
        public int? ProductAttributeId { get; set; }
        public  ProductAttribute? ProductAttribute { get; set; }

        public string EnName { get; set; }
        public string ArName { get; set; }
        public decimal Price { get; set; }
        public bool IsPreSelected { get; set; }
        public bool UsePercentage { get; set; }

        
          
        public int? OdooProductAttributeOdooValueId { get; set; }


        [UIHint("Color")]
        [Display(Name = "Color")]
        public string? Color { get; set; }
        public string? Picture { get; set; }
    }
}
