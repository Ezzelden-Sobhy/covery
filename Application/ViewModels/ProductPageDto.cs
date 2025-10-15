using Application.ViewModels.HomePage;
using Application.ViewModels.TopFilter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class ProductPageDto
    {
        public IEnumerable<SectionProductLightVM>? Products { get; set; }
        public IEnumerable<SectionCategoryLightVM>? Categories { get; set; }
        public TopFilterViewModel? TopFilter { get; set; }

        public SortBy SortBy { get; set; }
        public List<int> AvailablePageSizes { get; set; } = new List<int> { 10 , 15 , 20 };

        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
        public int? Total { get; set; }

    }
}
