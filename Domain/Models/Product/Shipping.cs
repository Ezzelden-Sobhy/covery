using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class Shipping
    {
        public string? DeliveryDate      { get; set; }
          public decimal? AdditionalShippingCharge { get; set; }
        public bool FreeShipping     { get; set; }
    }
}
