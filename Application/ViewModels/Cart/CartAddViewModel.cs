using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Cart
{
    public class CartAddViewModel
    {
        public int ProductId { get; set; }
        public string? UserId { get; set; }
        public int Quantity { get; set; } = 1;
        public List<int>? selectedAttributeValues { get; set; }
        public string? language { get; set; } = "en";

    }
}
