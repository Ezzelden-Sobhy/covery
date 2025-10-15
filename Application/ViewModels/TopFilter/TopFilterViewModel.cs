using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.TopFilter
{
    public class TopFilterViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public SortBy SortBy { get; set; }
        public List<int> AvailablePageSizes { get; set; } = new List<int> { 20, 50, 100 };

        public int PageSize { get; set; }
        public List<int> CategoryIds { get; set; }
        public int? SetId { get; set; }
        public string Search { get; set; }
    }
}
