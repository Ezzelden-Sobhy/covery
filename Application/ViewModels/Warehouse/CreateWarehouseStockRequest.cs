using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class CreateWarehouseStockRequest
    {

        public int? ProductAttributeCombinationId { get; set; }
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public int StockQuantity { get; set; }

    }
}
