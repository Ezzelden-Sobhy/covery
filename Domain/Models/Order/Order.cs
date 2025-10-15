using Domain.Models.Base;
using Domain.Models.Coupon;
using Domain.Models.Order.Return;
using Domain.Models.Paymob;
using Domain.Models.Product;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Order
{
    public class Order : EntityBase<int>
    {
        public string? OdooOrderId { get; set; }
        public string? GuestMobile { get; set; }
        public string? Email { get; set; }
        public int? UserAddressId { get; set; }
        public UserAddress? UserAddress { get; set; }

        public decimal Subtotal { get; set; }
        public decimal SubtotalNet { get; set; }
        public decimal TotalPriceAfterDiscount { get; set; }
        public decimal VAT { get; set; }
        public decimal GrandTotal { get; set; }

        [Display(Name = "Delivery Price")]
        [DefaultValue(0)]
        public decimal DeliveryPrice { get; set; }

        public OrderStatus OrderStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        public bool CancelStatus { get; set; }

        public string? CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }

        public int? AppliedCouponId { get; set; }
        public CouponCode? AppliedCoupon { get; set; }
        public decimal DiscountAmount { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<ReturnOrder>? ReturnOrders { get; set; }
        public ICollection<OrderTransaction> OrderTransactions { get; set; } = new List<OrderTransaction>();
        public ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();
        public ICollection<PaymobCallback>? PaymobCallbacks { get; set; }


        public bool OrderReturnedInOdoo { get; set; }

        [DefaultValue(false)]
        public bool IsFreeShipping { get; set; }
    }


    public enum PaymentType
    {
        [Display(Name = "Cash")] Cash,
        [Display(Name = "Credit Card")] CreditCard,
        [Display(Name = "Mobile Wallet")] MobileWallet,
        [Display(Name = "VaLU")] VaLU,
        [Display(Name = "Apple Pay")] ApplePay,
    }

    public enum OrderStatus
    {
        [Display(Name = "Submitted")] Submitted,
        [Display(Name = "Pending")] Pending,
        [Display(Name = "Confirmed")] Confirmed,
        [Display(Name = "Out For Delivery")] OutForDelivery,
        [Display(Name = "Delivered")] Delivered,
        [Display(Name = "Canceled")] Canceled,
        [Display(Name = "Returned")] Returned,
        [Display(Name = "Refund")] Refund,
    }

    public enum ReturnStatus
    {
        [Display(Name = "Submitted")] Submitted,
        [Display(Name = "In Process")] InProcess,
        [Display(Name = "Completed")] Completed,
        [Display(Name = "Refunded")] Refunded,
        [Display(Name = "Rejected")] Rejected,
    }

    public enum OdooReturnStatus
    {
        [Display(Name = "Pending")] Pending,
        [Display(Name = "Not Paid")] NotPaid,
        [Display(Name = "Paid")] Paid,
        [Display(Name = "Partial Paid")] Partial,
    }

    public enum PaymentStatus
    {
        [Display(Name = "Not Paid")] NotPaid,
        [Display(Name = "Paid")] Paid,
    }
}