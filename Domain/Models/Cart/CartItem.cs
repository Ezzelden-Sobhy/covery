using Domain.Models.AttributeCombination;
using Domain.Models.Base;


namespace Domain.Models.Cart
{
    public class CartItem : EntityBase<int>
    {

        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public Domain.Models.Product.Product? Product { get; set; }
        public int? ProductAttributeCombinationId { get; set; }  
        public ProductAttributeCombination? ProductAttributeCombination { get; set; } 
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Tax { get; set; }
        public decimal TaxPercentage { get; set; } 
        public decimal TotalItemPrice { get; set; }  
        
        public bool NotReturnable { get; set; }
        public bool AllowCustomerReviews { get; set; }
        public ICollection<CartItemAttribute>? CartItemAttributes { get; set; } = new List<CartItemAttribute>();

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

        public decimal GetTaxAmount(bool isTaxIncluded)
        {
            if (isTaxIncluded)
                return (Price * Quantity).CalculateTaxFromPriceWithTax((double)TaxPercentage);
            else
                return (Price * Quantity).CalculateTaxFromPriceWithoutTax((double)TaxPercentage);
        }

    }



}
