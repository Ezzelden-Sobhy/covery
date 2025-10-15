using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Coupon
{
    public class CouponCodeWithCategory : EntityBase<int>
    {
        public int CategoryId { get; set; }
        public int CouponCodeId { get; set; }

        public Domain.Models.Category.Category? Category { get; set; }
        public CouponCode? CouponCode { get; set; }






        [NotMapped]
        [DisplayName("Categories")]
        public IEnumerable<int>? Categories { get; set; }
    }
}
