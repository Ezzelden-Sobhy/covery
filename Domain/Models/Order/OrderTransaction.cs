using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Order
{
    public class OrderTransaction : EntityBase<int>
    {
        public string? UserId { get; set; }
        public int? OrderId { get; set; }
        public string? Message { get; set; }
        public Order? Order { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
