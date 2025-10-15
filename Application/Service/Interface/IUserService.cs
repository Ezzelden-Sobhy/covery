using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Logins;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.OdooVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IUserService : IService
    {
        #region Dashboard User

        public Task<IdentityResultViewModel> AddDashboardUserAsync(RegisterDashboardVM userViewModel, string? currentUserId = null);
        public Task<IdentityResultViewModel> UpdateUserAsync(UpdateDashboardVM userViewModel, string? currentUserId = null);

        #endregion

        public Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersTable(JqueryDataTablesParameters table);
        public Task<UpdateDashboardVM?> GetUserVMAsync(string id);
        public Task<bool> AnyAsync(string id);
        public Task<bool> LockUserAsync(string id);
        public Task<UserDetailsVM?> GetUserDetailsVM(string id);
        public Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersDatatable(JqueryDataTablesParameters table, Roles? role = null);
        public Task<SelectList> GetSalesSelectList(string? selectedValue = null);
        public Task<IdentityResultViewModel> AddWebUserAsync(RegisterViewModel userViewModel);
        public Task<bool> ForgetPassword(ForgetPasswordApi model);

        public Task<OdooUser?> GetUserByIdAsync(string id);
        public Task<UserSettingsVm?> GetUserSettings(string userid);
        public Task<bool> UpdateUserSettings(string userid, UserSettingsVm? settings);

        
        Task<IdentityResultViewModel> LoginUserAPIAsync(LoginApiViewModel model, string language, ApiClient client);
        Task<ApplicationUser> EnsureGuestUserAsync(HttpContext context);
    }
}
