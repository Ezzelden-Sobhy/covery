using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ProductReviewTip : EntityBase<int>
    {
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string? EnDescription { get; set; }
        public string? ArDescription { get; set; }
        public string Picture { get; set; }


        public int ProductId { get; set; }
        public Domain.Models.Product.Product? Product { get; set; }
    }
}
