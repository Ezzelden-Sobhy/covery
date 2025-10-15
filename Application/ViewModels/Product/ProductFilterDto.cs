using Application.ViewModels.Attributes;
using Application.ViewModels.Tag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductFilterDto
    {
        public IEnumerable<ProductAttributeMappingDto>? ProductAttributeMappingDtos { get; set; }
        public IEnumerable<TagVM>?  Tags { get; set; }


    }
}
