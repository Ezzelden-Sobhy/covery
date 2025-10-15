using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class PriceVM
    {
        [DisplayName("Price")]
        public decimal ProductPrice { get; set; }
        [DisplayName("Old Price")]
        public decimal? OldPrice { get; set; }
        [DisplayName("Product Cost")]
        public decimal? ProductCost { get; set; }
        [DisplayName("Disable Buy Button")]
        public bool DisableBuyButton { get; set; }
        [DisplayName("Disable Fav list Button")]
        public bool DisableFavlistButton { get; set; }

    }
}
