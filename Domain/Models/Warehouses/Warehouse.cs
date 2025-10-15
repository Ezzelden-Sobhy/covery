using Domain.Models.Base;
using Domain.Models.Warehouse;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Warehouses
{
    public  class Warehouse : EntityBase<int>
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
        public ICollection<WarehouseStock>? WarehouseStock { get; set; }



    }
}
