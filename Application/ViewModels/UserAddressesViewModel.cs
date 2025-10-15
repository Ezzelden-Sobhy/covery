using Application.ViewModels.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class UserAddressesViewModel
    {
        public IEnumerable<UserAddressDataTable>? Addresses { get; set; }
        public UserAddressVM? SelectedAddress { get; set; } 
    }
}
