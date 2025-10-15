using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class UserFavorite : EntityBase<int>
    {

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string UserId { get; set; }
        public ApplicationUser?   User { get; set; }
    }
}
