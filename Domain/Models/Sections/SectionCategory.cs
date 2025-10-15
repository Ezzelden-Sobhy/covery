using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Sections
{
    public class SectionCategory : EntityBase<int>
    {
        [DisplayName("Categories")]
        public int CategoryId { get; set; }
        public Domain.Models.Category.Category? Category { get; set; }

        public int SectionId { get; set; }
        public Section? Section { get; set; }





        [NotMapped]
        [DisplayName("Categories")]
        public IEnumerable<int>? Categories { get; set; }

    }
}
