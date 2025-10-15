using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Subscriber : EntityBase<int>
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
