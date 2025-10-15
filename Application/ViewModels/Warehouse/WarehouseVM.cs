using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Warehouse
{
    public class WarehouseVM : EntityBase<int>
    {
        public int? OdooWarehouseId { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Warehouse Name")]
        public string Name { get; set; }
        [UIHint("TextArea")]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [UIHint("TextArea")]
        [Display(Name = "Location")]
        public string? Location { get; set; }


        [Display(Name = "Code")]
        [DefaultValue("W")]
        public string Code { get; set; }

    }
}
