using Application.Service.Interface.CouponStrategy;
using Domain.Models.Cart;
using Domain.Models.Coupon;
using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation.CouponStrategy
{
    public class OrderCouponStrategy : ICouponStrategy
    {
        public decimal CalculateDiscount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            decimal subtotalNet = order.OrderItems.Sum(item => item.GetTotalNetPrice(isTaxIncluded) );
            return subtotalNet * (decimal)coupon.DiscountPercentage / 100;
        }

        // New method for VAT-inclusive discount calculation
        public decimal CalculateDiscountOnGrossAmount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            if (isTaxIncluded)
            {
                decimal subtotalGross = order.OrderItems.Where(e => !e.Deleted).Sum(item => item.Price * item.Quantity);
                return subtotalGross * (decimal)coupon.DiscountPercentage / 100;
            }
            else
            {
                return CalculateDiscount(order, coupon, isTaxIncluded);
            }
        }

    }

}
