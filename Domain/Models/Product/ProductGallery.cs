using Domain.Models.Base;
using Microsoft.AspNetCore.Mvc.Formatters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Domain.Models.Product
{
    public class ProductGallery : EntityBase<int>
    {

        [Display(Name = "Picture")]
       public string? Picture { get; set; }

        public int ProductId { get; set; }
        public Product?  Product { get; set; }
    }




    public class ProductMediaVM
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }
        [Display(Name = "Picture")]
        public string? Picture { get; set; }
        public bool Hidden { get; set; }
    }



    public class ProductMediaLightVM
    {
        public int Id { get; set; }

        [UIHint("Multi350_230Uploader")]
        public string? Picture { get; set; }
        public int ProductId { get; set; }
        public bool Hidden { get; set; }

    }

}
