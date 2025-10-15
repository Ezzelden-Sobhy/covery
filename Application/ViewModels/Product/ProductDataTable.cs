using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using Microsoft.AspNetCore.Mvc.Formatters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductDataTable
    {
        [IncludeInReport(Order = 1)]
        [SearchableString]
        public int Id { get; set; }
        [IncludeInReport(Order = 2)]
        [SearchableString]
        public string? ArName { get; set; }
        [IncludeInReport(Order = 3)]
        [SearchableString]
        public string? EnName { get; set; }

        [IncludeInReport(Order = 4)]
        [SearchableString]
        public string Picture { get; set; }

        [DisplayName("Brand Name")]
        [IncludeInReport(Order = 5)]
        [SearchableString]
        public string? BrandName { get; set; }
        [DisplayName("Tax Category Name")]
        [IncludeInReport(Order = 7)]
        [SearchableString]
        public int DisplayOrder { get; set; }
        [IncludeInReport(Order = 7)]
        [SearchableString]
        public DateTime? CreatedOnUtc { get; set; }
        public int? SectionId { get; set; }
        public int? ParentProductId { get; set; }

    }
}
