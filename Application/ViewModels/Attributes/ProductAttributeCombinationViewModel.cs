using Domain.Models.AttributeCombination;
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
    public class ProductAttributeCombinationViewModel : EntityBase<int>
    {
        public int ProductId { get; set; }

        public decimal Price { get; set; }
        public List<int>? SelectedAttributeValueIds { get; set; }

        [DisplayName("Attributes")]
        public string? CombinationValuesNames { get; set; }
        public string? SKU { get; set; }
        public string? Description { get; set; }
        public int StockQuantity { get; set; }
        public bool Published { get; set; }

        public ICollection<ProductAttributeMapping>? ProductAttributeMappings { get; set; }
    }
}
