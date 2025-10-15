
using Application.ViewModels.AccountViewModels;

namespace Application.Service.Interface
{
    public interface IGuestUserService 
    {
        Task LinkGuestDataToUserAsync(string userId, string mobile);
        Task LinkGuestDataToUserAsync(string userId, string identifier, VerificationMethod verificationMethod);
    }
}
