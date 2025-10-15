using Application.Service.Interface.CouponStrategy;
using Domain.Models.Coupon;
using Domain.Models.Order;


namespace Application.Service.Implementation.CouponStrategy
{
    public class ProductCouponStrategy : ICouponStrategy
    {
        public decimal CalculateDiscount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            return order.OrderItems.Where(e => coupon.CouponCodeWithProducts.Any(c => c.ProductId == e.ProductId && !c.Deleted) && !e.Deleted)
                .Sum(item => item.GetTotalNetPrice(isTaxIncluded) * (decimal)coupon.DiscountPercentage / 100);
        }

        public decimal CalculateDiscountOnGrossAmount(Order order, CouponCode coupon, bool isTaxIncluded)
        {
            if (isTaxIncluded)
            {
                return order.OrderItems.Where(e => coupon.CouponCodeWithProducts.Any(c => c.ProductId == e.ProductId && !c.Deleted) && !e.Deleted)
                    .Sum(item => (item.Price * item.Quantity) * (decimal)coupon.DiscountPercentage / 100);
            }
            else
            {
                return CalculateDiscount(order, coupon, isTaxIncluded);
            }
        }
    }

}
