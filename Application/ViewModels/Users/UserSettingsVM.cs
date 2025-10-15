
using Domain.Models;
using Domain.Models.Constants;

namespace Application.ViewModels.Users;

public  class UserSettingsVm
{
    public UserSettingsVm(ApplicationUser? user)
    {
        Language = Extantion.GetLanguageTypeByCode(user?.LoginInfo?.Language)  ;
    }
    public UserSettingsVm()
    {
    }
    public LanguageType Language { get; set; }
}