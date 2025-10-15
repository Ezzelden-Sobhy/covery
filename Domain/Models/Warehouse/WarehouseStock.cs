using Domain.Models.AttributeCombination;
using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Warehouse
{
    public class WarehouseStock : EntityBase<int>
    {
        public int WarehouseId { get; set; }
        public Domain.Models.Warehouses.Warehouse Warehouse { get; set; }
        public int? ProductAttributeCombinationId { get; set; }
        public ProductAttributeCombination? ProductAttributeCombination { get; set; }

        public int? ProductId { get; set; }
        public Domain.Models.Product.Product? Product { get; set; }

        [DefaultValue(0)]
        public int StockQuantity { get; set; }

        [Display(Name = "Available Quantity")]
        [DefaultValue(0)]
        public int AvailableQuantity { get; set; }

        [Display(Name = "Saved Quantity")]
        [DefaultValue(0)]
        public int SavedQuantity { get; set; }




    }
}
