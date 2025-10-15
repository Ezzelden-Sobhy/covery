using System.ComponentModel;

namespace Application.DTO.Order
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public List<string>? CategoryName { get; set; }
        public string? Picture { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        
        public int Returnable { get; set; }
        public int Returned { get; set; }
        
        public int PendingReturnable { get; set; }
        
        
        public decimal Tax { get; set; }
        [DisplayName("Total Price")]
        public decimal TotalItemPrice { get; set; }

        [DisplayName("Combination Values Names")]
        public string? CombinationValuesNames { get; set; }
        
        public bool HasHistory { get; set; }
        public bool AllowToReturn { get; set; }
        
        public bool NotReturnable { get; set; }
        public bool AllowCustomerReviews { get; set; }
        public bool AllQuantityReturned { get; set; }
        
        
        public bool Reviewed { get; set; }

        


    }
}
