using Domain.Models.Base;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductReviewDataTable : EntityBase<int>
    {
        [IncludeInReport(Order = 1)]
        [SearchableString]
        public string? ProductName { get; set; }
        
        
        [IncludeInReport(Order = 2)]
        [SearchableString]
        public int? OrderId { get; set; }
        
        
        [IncludeInReport(Order = 3)]
        [SearchableString]
        public string? OrderItemId { get; set; }
        
        [IncludeInReport(Order = 4)]
        [SearchableString]
        public string? BrandName { get; set; }
        [IncludeInReport(Order = 5)]
        [SearchableString]
        public string? Email { get; set; }
        [IncludeInReport(Order = 6)]
        [SearchableString]
        public string? Note { get; set; }
        [IncludeInReport(Order = 7)]
        [SearchableString]
        public double Rate { get; set; }
        [IncludeInReport(Order = 8)]
        [SearchableString]
        public bool IsApproved { get; set; }
        
        [IncludeInReport(Order = 9)]
        [SearchableString]
        public bool IsRejected { get; set; }

    }
}
