using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class State: EntityBase<int>
    {
        public string ArName { get; set; }

        public string EnName { get; set; }
        public ICollection<UserAddress>? UserAddresses { get; set; }
        public ICollection<Domain.Models.City.City>?  Cities { get; set; }
    }
}
