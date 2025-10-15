using Domain.Models.ProductAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class WarehouseProductAttributeCombinationViewModel
    {
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public List<ProductAttributeCombinationDto>? ExistingCombinations { get; set; }
        public List<ProductAttributeMapping>? AvailableAttributes { get; set; }
    }
}
