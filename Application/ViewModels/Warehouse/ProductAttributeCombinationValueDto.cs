using Application.ViewModels.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class ProductAttributeCombinationValueDto
    {
        public int Id { get; set; }
        public int ProductAttributeValueId { get; set; }
        public ProductAttributeValueDto ProductAttributeValue { get; set; }
    }
}
