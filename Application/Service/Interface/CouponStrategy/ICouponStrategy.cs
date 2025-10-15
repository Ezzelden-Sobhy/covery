using Domain.Models.Cart;
using Domain.Models.Coupon;
using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface.CouponStrategy
{
    public interface ICouponStrategy
    {
        decimal CalculateDiscount(Order order, CouponCode coupon, bool isTaxIncluded);
        decimal CalculateDiscountOnGrossAmount(Order order, CouponCode coupon, bool isTaxIncluded);
    }
}
