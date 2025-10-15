using Domain.Models.Coupon;
using Domain.Models.Order;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.Order
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string? OdooOrderId { get; set; }

        public string? UserId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalNet { get; set; }
        public decimal TotalPriceAfterDiscount { get; set; }
        public decimal VAT { get; set; }
        public decimal GrandTotal { get; set; }
        public int UserAddressId { get; set; }
        public int? AppliedCouponId { get; set; }
        public CouponCode? AppliedCoupon { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DeliveryPrice { get; set; }

        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

    }
}
