using Domain.Models;
using Domain.Models.Order;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Order
{
    public class OrderDataTable 
    {
        [IncludeInReport(Order =1)]
        [SearchableString]
        public int Id { get; set; }
        [IncludeInReport(Order =2)]
        [SearchableString]
        public string? CreatedBy { get; set; }
        [IncludeInReport(Order = 3)]
        [SearchableString]
        public string? MobileNumber { get; set; }
        [IncludeInReport(Order = 4)]
        [SearchableString]
        public DateTime CreatedOnUtc { get; set; } 
        [IncludeInReport(Order = 5)]
        [SearchableString]
        public DateTime UpdatedOnUtc { get; set; } 
        [IncludeInReport(Order = 6)]
        [SearchableString]
        public decimal GrandTotal { get; set; }
        [IncludeInReport(Order = 7)]
        [SearchableString]
        public decimal DeliveryPrice { get; set; }
        [IncludeInReport(Order = 8)]
        [SearchableString]
        public decimal VAT { get; set; }
        [IncludeInReport(Order = 9)]
        [SearchableString]
        public decimal DiscountAmount { get; set; }
        [IncludeInReport(Order = 10)]
        [SearchableString]
        public OrderStatus OrderStatus { get; set; }
        [IncludeInReport(Order = 11)]
        [SearchableString]
        public PaymentType PaymentType { get; set; }
        [IncludeInReport(Order = 12)]
        [SearchableString]
        public PaymentStatus PaymentStatus { get; set; }
        [IncludeInReport(Order = 13)]
        [SearchableString]
        public string? CityName { get; set; }
        [IncludeInReport(Order = 14)]
        [SearchableString]
        public string? CountryName { get; set; }
        [IncludeInReport(Order = 15)]
        [SearchableString]
        public string? Area { get; set; }
        [IncludeInReport(Order = 16)]
        [SearchableString]
        public string? Building { get; set; }
        
        [IncludeInReport(Order = 17)]
        [SearchableString]
        public string? OdooOrderId { get; set; }
        
        [IncludeInReport(Order = 18)]
        [SearchableString]
        public bool OrderReturnedInOdoo { get; set; }

        [IncludeInReport(Order = 19)]
        [SearchableString]
        public bool CancelStatus { get; set; }

        [IncludeInReport(Order = 20)]
        [SearchableString]
        public bool IsFreeShipping { get; set; }

        [IncludeInReport(Order = 21)]
        [SearchableString]
        public AddressType? AddressType { get; set; }


    }
}
