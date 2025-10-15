using Application.DTO.Order;
using Domain.Models;
using Domain.Models.Coupon;
using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Order
{
    public class OrderVM
    {
        public int Id { get; set; }
        public string? OdooOrderId { get; set; }

        public string? UserId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalNet { get; set; }
        public decimal TotalPriceAfterDiscount { get; set; }
        public decimal VAT { get; set; }
        public decimal GrandTotal { get; set; }
        public int? AppliedCouponId { get; set; }
        public CouponCode? AppliedCoupon { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DeliveryPrice { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

        public DateTime CreatedOnUtc { get; set; } 


        public string? CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
        public int UserAddressId { get; set; }
        public UserAddress? UserAddress { get; set; }
        
        public bool AllowReturn { get; set; }
        

    }
}
