using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.CustomNotification;

public class CustomNotificationVM : EntityBase<int>
{

    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Title")]
    public string? Title { get; set; }

    [UIHint("Textarea")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    public string? Content { get; set; }


    public int SentCount { get; set; }


}
