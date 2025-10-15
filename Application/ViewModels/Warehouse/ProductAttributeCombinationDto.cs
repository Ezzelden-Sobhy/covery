using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class ProductAttributeCombinationDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string CombinationValuesNames { get; set; }
        public decimal Price { get; set; }
        public string? SKU { get; set; }
        public int StockQuantity { get; set; }
        public bool Published { get; set; }
        public List<ProductAttributeCombinationValueDto> CombinationValues { get; set; }
    }
}
