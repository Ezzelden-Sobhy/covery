using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class WarehouseCategoryVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ParentCategoryName { get; set; }
        public string? Picture { get; set; }
    }
}
