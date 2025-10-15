using Domain.Models.AttributeCombination;
using Domain.Models.Base;
using Domain.Models.Order.Return;
using Domain.Models.Product;

namespace Domain.Models.Order
{
    public class OrderItem : EntityBase<int>
    {
        public int OrderId { get; set; }
        public int? VariantId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Domain.Models.Product.Product? Product { get; set; }

        public int? ProductAttributeCombinationId { get; set; }
        public ProductAttributeCombination? ProductAttributeCombination { get; set; }

        public int Quantity { get; set; }
        public int Returned { get; set; }
        
        public int PendingReturnable { get; set; }
        
        public int Returnable { get; set; }
        
        public bool AllowToReturn { get; set; }
        public bool AllQuantityReturned { get; set; }
        
        public decimal Price { get; set; }
        public decimal Tax { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TotalItemPrice { get; set; }
        
        
        public bool NotReturnable { get; set; }
        public bool AllowCustomerReviews { get; set; }
        
        public ICollection<OrderItemAttribute> OrderItemAttributes { get; set; } = new List<OrderItemAttribute>();
        public ICollection<ReturnOrderItem>? ReturnOrderItem { get; set; } 
        public ProductReview? ProductReview { get; set; } 

        public decimal GetNetPrice(bool isTaxIncluded)
        {
            if (isTaxIncluded)
                return Price - Price.CalculateTaxFromPriceWithTax((double)TaxPercentage);
            else
                return Price;
        }

        public decimal GetTotalNetPrice(bool isTaxIncluded)
        {
            return GetNetPrice(isTaxIncluded) * Quantity;
        }
    }
}
