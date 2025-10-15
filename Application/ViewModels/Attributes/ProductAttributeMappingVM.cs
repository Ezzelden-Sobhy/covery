using Domain.Models.Base;
using Domain.Models.ProductAttributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Attributes
{
    public class ProductAttributeMappingVM : EntityBase<int>
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        [DisplayName("Product Attribute")]
        public int ProductAttributeId { get; set; }

        [DisplayName("Include In Filter")]
        public bool IncludeInFilter { get; set; }

        [DisplayName("Attribute Name")]
        public string? AttributeName { get; set; }

        public AttributeType AttributeType { get; set; }
    }
}
