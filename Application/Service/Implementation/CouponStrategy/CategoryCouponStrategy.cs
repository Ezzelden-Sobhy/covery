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
    public class CategoryCouponStrategy : ICouponStrategy
    {
        public decimal CalculateDiscount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            decimal discountAmount = 0;
            foreach (var item in order.OrderItems)
            {
                if (item.Product.ProductCategories.Any(category =>  coupon.CouponCodeWithCategories.Any(c => c.CategoryId == category.CategoryId)))
                {
                    discountAmount += item.GetTotalNetPrice(isTaxIncluded) * (decimal)coupon.DiscountPercentage / 100;
                }
            }
            return discountAmount;
        }
        // New method for VAT-inclusive discount calculation
        public decimal CalculateDiscountOnGrossAmount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            if (isTaxIncluded)
            {
                decimal discountAmount = 0;
                foreach (var item in order.OrderItems.Where(e => !e.Deleted))
                {
                    if (item.Product.ProductCategories.Any(category => coupon.CouponCodeWithCategories.Any(c => c.CategoryId == category.CategoryId)))
                    {
                        discountAmount += (item.Price * item.Quantity) * (decimal)coupon.DiscountPercentage / 100;
                    }
                }
                return discountAmount;
            }
            else
            {
                return CalculateDiscount(order, coupon, isTaxIncluded);
            }
        }
    }

}
