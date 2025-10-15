using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class RelatedProducts : EntityBase<int>
    {
        public int ParentProductId { get; set; }
        public Product? ParentProduct { get; set; }

        [DisplayName("Related Products")]
        public int RelatedProductId { get; set; }
        public Product? RelatedProduct { get; set; }
    }
}
