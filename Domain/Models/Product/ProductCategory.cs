using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class ProductCategory : EntityBase<int>
    {

        public int ProductId { get; set; }
        public Product? Product { get; set; }


        public int CategoryId { get; set; }
        public Domain.Models.Category.Category? Category { get; set; }

    }
}
