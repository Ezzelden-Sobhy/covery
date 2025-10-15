using Domain.Models.Base;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class SQSNotification  : EntityBase<int>
    {
        public int? OdooProductId { get; set; }
        public int? ProductId { get; set; }
        public int? OdooWarehouseId { get; set; }
        public int? WarehouseId { get; set; }
        public int? OdooClientId { get; set; }
        public int? ClientId { get; set; }
        public int? OdooBrandId { get; set; }
        public int? BrandId { get; set; }
        public int? OdooCategoryId { get; set; }
        public int? CategoryId { get; set; }
        public string? Note { get; set; }
        public bool Resend { get; set; }
        public OperationType OperationType { get; set; }
        public Status Status { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
    public enum OperationType
    {
        [Display(Name = " Add Product")]
        AddProduct,
        [Display(Name = "EditProduct")]
        EditProduct,
        [Display(Name = " Add Warehouse")]
        AddWarehouse,
        [Display(Name = " Edit Warehouse")]
        EditWarehouse,
        [Display(Name = " Add User")]
        AddUser,
        [Display(Name = " Edit User")]
        EditUser,
        [Display(Name = " Add Category")]
        AddCategory,
        [Display(Name = " Edit Category")]
        EditCategory,
        [Display(Name = " Add Brand")]
        AddBrand,
        [Display(Name = " Edit Brand")]
        EditBrand,
        [Display(Name = "PushProductSQS")]
        PushProductSQS,
        [Display(Name = "PushCategorySQS")]
        PushCategorySQS,
        [Display(Name = "PushClientSQS")]
        PushUserSQS,
        [Display(Name = "PushWarehouseSQS")]
        PushWarehouseSQS,
        Exception,
    }
    public enum Status
    {
        Pending,
        Logged,
        Requested,
        Responded,
        SubmittedToSQS,
        StockRecieved,
        StockProcessed,
        Failed
    }

    public class SQSNotificationsTableVM
    {
        [SearchableString]
        [Sortable(Default = false)]
        public int Id { get; set; }

        [IncludeInReport(Order = 1)]
        [SearchableString]
        [Sortable]
        [Display(Name = "Note")]
        public string? Note { get; set; }

        [IncludeInReport(Order = 2)]
        [SearchableString]
        [Sortable]
        [Display(Name = "Resend")]
        public bool Resend { get; set; }

        [IncludeInReport(Order = 3)]
        [SearchableString]
        [Sortable]
        [Display(Name = "Operation Type")]
        public string? OperationType { get; set; }

        [IncludeInReport(Order = 4)]
        [SearchableString]
        [Sortable]
        [Display(Name = "Status")]
        public string? Status { get; set; }


        [IncludeInReport(Order = 5)]
        [SearchableString]
        [Sortable]
        [Display(Name = "Create Date")]
        public DateTime? CreatedOnUtc { get; set; }



    }
}
