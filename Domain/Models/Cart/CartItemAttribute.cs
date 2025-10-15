using Domain.Models.Base;
using Domain.Models.ProductAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Cart
{
    public class CartItemAttribute : EntityBase<int>
    {
        public int CartItemId { get; set; }
        public CartItem CartItem { get; set; }

        public int ProductAttributeMappingId { get; set; }
        public ProductAttributeMapping ProductAttributeMapping { get; set; }

        public int ProductAttributeValueId { get; set; }
        public ProductAttributeValue ProductAttributeValue { get; set; }

    }
}
