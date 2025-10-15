using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Sections
{
    public class SectionProduct : EntityBase<int>
    {
        [DisplayName("Products")]
        public int ProductId { get; set; }
        public Domain.Models.Product.Product? Product { get; set; }



        public int SectionId { get; set; }
        public Section? Section { get; set; }


    }
}
