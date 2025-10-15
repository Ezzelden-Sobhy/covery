using Application.ViewModels.HomePage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Category
{
    public class CategoryWithProductsVM
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public List<SectionProductLightVM>? Products { get; set; }
    }
}
