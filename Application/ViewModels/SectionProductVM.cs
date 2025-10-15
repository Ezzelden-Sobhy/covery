using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class SectionProductVM : EntityBase<int>
    {
        public int ProductId { get; set; }
        public int SectionId { get; set; }
        public string? ProductName { get; set; }
    }
}
