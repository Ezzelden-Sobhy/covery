using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Coupon
{
    public class CartCoupon : EntityBase<int>
    {
        public int CartId { get; set; }
        public Domain.Models.Cart.Cart Cart { get; set; }

        public int CouponCodeId { get; set; }
        public CouponCode CouponCode { get; set; }

        public decimal DiscountAmount { get; set; } 
    }
}
