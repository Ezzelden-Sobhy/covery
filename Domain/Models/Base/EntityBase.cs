using Domain.Models.Base.Extentions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Domain.Models.Base
{
    public class EntityBase<IDType> : IModifyable, IEntity, ICUTracking where IDType : struct
    {
        public IDType Id { get; set; }
        [DisplayName("Created At")]
        public DateTime CreatedOnUtc { get; set; } = Extantion.AddUtcTime();
        [DisplayName("Updated At")]
        public DateTime UpdatedOnUtc { get; set; } = Extantion.AddUtcTime();

        [Display(Name = "Display Order")]
        [DefaultValue(10)]
        public int? DisplayOrder { get; set; }

        [Display(Name = "Hidden")]
        [Required(ErrorMessage = "*")]
        [DefaultValue(false)]
        public bool Hidden { get; set; }

        [ScaffoldColumn(false)]
        [Required(ErrorMessage = "*")]
        [DefaultValue(false)]
        public bool Deleted { get; set; }
    }
}
