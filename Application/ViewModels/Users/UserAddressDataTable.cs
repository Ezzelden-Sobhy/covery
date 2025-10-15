using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Users
{
    public class UserAddressDataTable : EntityBase<int>
    {
        public string? Name { get; set; }
        [DisplayName("Mobile Number")]
        public string? MobileNumber { get; set; }
        public string? Building { get; set; }
        public string? Area { get; set; }
        [DisplayName("Pin Code")]
        public string? PinCode { get; set; }
        public string? Note { get; set; }
        [DisplayName("City Name")]
        public string? CityName { get; set; }
        [DisplayName("State Name")]
        public string? StateName { get; set; }
        [DisplayName("Default Address")]
        public bool DefaultAddress { get; set; }
    }
}
