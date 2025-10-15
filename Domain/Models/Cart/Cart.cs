using Domain.Models.Base;
using Domain.Models.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Cart
{
    public class Cart : EntityBase<int>
    {
        public string? UserId { get; set; } 
        public ApplicationUser? User { get; set; }

        public decimal Subtotal { get; set; }
        public decimal SubtotalNet { get; set; }
        public decimal TotalPriceAfterDiscount { get; set; }
        public decimal VAT { get; set; } 
        public decimal GrandTotal { get; set; }
        public ICollection<CartItem>? CartItems { get; set; }



        public int? AppliedCouponId { get; set; }
        public CouponCode? AppliedCoupon { get; set; }
        public decimal DiscountAmount { get; set; }


        public bool MovedToCart { get; set; }
    }
}
