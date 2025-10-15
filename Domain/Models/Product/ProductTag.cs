using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class ProductTag : EntityBase<int>
    {

        public  int ProductId { get; set; }
        public  Product? Product { get; set; }



        public int TagId { get; set; }
        public Tag?  Tag { get; set; }




    }
}
