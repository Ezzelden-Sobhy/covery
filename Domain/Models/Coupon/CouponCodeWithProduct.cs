using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Coupon
{
    public class CouponCodeWithProduct : EntityBase<int>
    {
        public int ProductId { get; set; }
        public int CouponCodeId { get; set; }

        public Domain.Models.Product.Product? Product { get; set; }
        public CouponCode? CouponCode { get; set; }
    }
}
