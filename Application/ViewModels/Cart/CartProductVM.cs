using Domain.Models.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Cart
{
    public class CartProductVM
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public List<CartItemVM>? Items { get; set; } = new List<CartItemVM>();
        public decimal Subtotal { get; set; }
        public decimal TotalPriceAfterDiscount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VAT { get; set; }
        public decimal GrandTotal { get; set; }
        public CouponCode? AppliedCoupon { get; set; }

    }
}
