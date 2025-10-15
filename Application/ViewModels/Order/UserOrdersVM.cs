using Application.DTO.Order;
using Domain.Models.Order;
using System.ComponentModel;

namespace Application.ViewModels.Order
{
    public class UserOrdersVM
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public decimal GrandTotal { get; set; }
        public int ReturnOrderDuration { get; set; }
        
        public OrderStatus OrderStatus { get; set; }
        [DisplayName("Created At")]
        public DateTime CreatedOnUtc { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
