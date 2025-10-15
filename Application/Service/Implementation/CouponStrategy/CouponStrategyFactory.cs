using Application.Service.Interface.CouponStrategy;
using Domain.Models.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation.CouponStrategy
{
    public class CouponStrategyFactory
    {
        public ICouponStrategy GetStrategy(CouponType couponType)
        {
            return couponType switch
            {
                CouponType.AssignedToOrder => new OrderCouponStrategy(),
                CouponType.AssignedToCategory => new CategoryCouponStrategy(),
                CouponType.AssignedToProduct => new ProductCouponStrategy(),
                _ => throw new NotImplementedException("Unsupported coupon type")
            };
        }
    }

}
