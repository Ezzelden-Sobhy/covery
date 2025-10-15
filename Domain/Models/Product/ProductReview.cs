using Domain.Models.Base;
using Domain.Models.Order;

namespace Domain.Models.Product
{
    public class ProductReview : EntityBase<int>
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        public int? OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }
        
        public int? OrderId { get; set; }
        public Order.Order? Order { get; set; }
        
        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public string Note { get; set; }
        public double Rate { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }



    }
}
