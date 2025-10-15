using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class InventoryVM
    {

        [DisplayName("Stock Quantity")]
        public int? StockQuantity { get; set; }

        [DisplayName("Minimum Cart Qty")]
        public int? MinimumCartQty { get; set; }
        [DisplayName("Maximum Cart Qty")]
        public int? MaximumCartQty { get; set; }




        [DisplayName("Notify For Qty Below")]
        public int? NotifyForQtyBelow { get; set; }
        [DisplayName("Minimum Stock Qty")]
        public int? MinimumStockQty { get; set; }

    }
}
