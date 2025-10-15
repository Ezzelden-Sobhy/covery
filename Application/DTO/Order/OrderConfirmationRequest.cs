using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.Order
{
    public class OrderConfirmationRequest
    {
        public int OrderId { get; set; }
        public int AddressId { get; set; }
        public PaymentType PaymentType { get; set; }
        public string Language { get; set; }
    }
}
