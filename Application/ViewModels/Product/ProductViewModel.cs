using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Product
{
    public class ProductViewModel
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
        [UIHint("Picuploader")]
        public string? Picture { get; set; }
        [DisplayName("Category Name")]
        [IncludeInReport(Order = 5)]
        [SearchableString]
        public string? CategoryName { get; set; }

        [DisplayName("Brand Name")]
        [IncludeInReport(Order = 6)]
        [SearchableString]
        public string? BrandName { get; set; }

        [IncludeInReport(Order = 6)]
        public decimal ProductPrice { get; set; }

        [IncludeInReport(Order = 6)]
        public decimal LowestCombinePrice { get; set; }

        [DisplayName("Tax Category Name")]
        [IncludeInReport(Order = 7)]
        [SearchableString]
        public string? TaxCategoryName { get; set; }

        [Display(Name = "Display Order")]
        [IncludeInReport(Order = 8)]
        [SearchableString]
        public int? DisplayOrder { get; set; }

        [Display(Name = "Disable Buy Button")]
        [IncludeInReport(Order = 9)]
        public bool DisableBuyButton { get; set; }
        [Display(Name = "Disable Fav list Button")]
        [IncludeInReport(Order = 10)]
        public bool DisableFavlistButton { get; set; }
        [Display(Name = "Allow Customer Reviews")]
        [IncludeInReport(Order = 11)]
        public bool AllowCustomerReviews { get; set; }

        [IncludeInReport(Order = 12)]
        public int? OdooProductId { get; set; }

        [IncludeInReport(Order = 13)]
        [SearchableString]
        public bool Hidden { get; set; }

        [IncludeInReport(Order = 13)]
        [SearchableString]
        public bool Published { get; set; }

        [IncludeInReport(Order = 14)]
        [SearchableString]
        public DateTime? CreatedOnUtc { get; set; }
        [IncludeInReport(Order = 15)]
        [SearchableString]
        public DateTime? UpdatedOnUtc { get; set; }


    }
}
