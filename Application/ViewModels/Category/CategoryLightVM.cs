using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Category
{
    public class CategoryLightVM
    {
        public int ParentCategoryId { get; set; }
        public int Id { get; set; }
        public string? Name { get; set; }

        public Domain.Models.Category.Category? ParentCategory { get; set; }
        public ICollection<Domain.Models.Category.Category>? Subcategories { get; set; }

    }
    
    
    
    public class CategoryFilterVM
    {
        public int Id { get; set; }
        public IList<CategoryFilterVM>? Subcategories { get; set; }

    }
}
