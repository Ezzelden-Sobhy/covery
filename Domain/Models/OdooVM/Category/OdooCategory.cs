using System.ComponentModel.DataAnnotations.Schema;
using Domain.Models.Base;

namespace Domain.Models.OdooVM
{
    public class OdooCategory : EntityBase<int>
    {
        public int? OdooCategoryId { get; set; }
        
        
        public int? ParentOdooCategoryId { get; set; }
        public string? Name { get; set; }
        public string? ArName { get; set; }

        [ForeignKey("ParentOdooCategoryId")]
        public OdooCategory? ParentOdooCategory { get; set; }
    }
}
