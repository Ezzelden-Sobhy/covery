using Application.DTO.User;
using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Logins;
using Application.ViewModels.Users;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Data.Migrations;
using Data.Service;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.Transaction;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Service.Implementation
{
    public class UserService : ServiceBase<ApplicationUser>, IUserService
    {
        private readonly Interface.IEmailSender _emailSender;
        private readonly IConfigurationService _configurationService;
        private readonly IBlockService _blockService;
        private readonly WriteDbContext _context;
        private readonly IOdooTransactionService _odooTransactionService;
        private readonly IMapper _mapper;
        private readonly GetHeaders _getHeaders;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRoleService _roleService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IMemoryCache _cache;
        private readonly ITokenService _tokenService;

        public UserService(IMapper mapper, UserManager<ApplicationUser> userManager, IRoleService roleService, GetHeaders getHeaders, RoleManager<ApplicationRole> roleManager, Interface.IEmailSender emailSender, IConfigurationService configurationService, IBlockService blockService, IOdooTransactionService odooTransactionService, IMemoryCache cache, SignInManager<ApplicationUser> signInManager, WriteDbContext context, ITokenService tokenService)
        {
            _mapper = mapper;
            _userManager = userManager;
            _roleService = roleService;
            _getHeaders = getHeaders;
            _roleManager = roleManager;
            _emailSender = emailSender;
            _configurationService = configurationService;
            _blockService = blockService;
            _odooTransactionService = odooTransactionService;
            _cache = cache;
            _signInManager = signInManager;
            _context = context;
            _tokenService = tokenService;
        }


        #region Dashboard User


        public async Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersTable(JqueryDataTablesParameters table)
        {
            try
            {
                try
                {
                    IQueryable<ApplicationUser> query = _userManager.Users.Where(e => !Config.HiddenUsers().Contains(e.Id)).AsNoTracking();

                    query = SearchOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table.Columns);
                    query = SortOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table);

                    if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                    {
                        var q = table.Search.Value;
                        query = query.Where(e =>
                            e.Email!.ToLower().Contains(q)
                            ||
                            e.UserInfo.FullName.ToLower().Contains(q) ||
                            e.UserInfo.Mobile.ToLower().Contains(q) ||
                            e.UserInfo.NationalID.ToLower().Contains(q)
                        );
                    }
                    var size = await query.CountAsync();

                    var items = await query
                        .AsNoTracking()
                        .Skip(table.Start / table.Length * table.Length)
                        .Take(table.Length)
                        .ProjectTo<UserTableViewModel>(_mapper.ConfigurationProvider)
                        .ToArrayAsync();

                    return new JqueryDataTablesPagedResults<UserTableViewModel>
                    {
                        Items = items,
                        TotalSize = size
                    };
                }
                catch (Exception ex)
                {

                }
                return new JqueryDataTablesPagedResults<UserTableViewModel>
                {
                    TotalSize = 0
                };
            }
            catch (Exception e)
            {
            }
            return null;
        }

        public async Task<IdentityResultViewModel> AddDashboardUserAsync(RegisterDashboardVM userViewModel, string? currentUserId = null)
        {

            var emailExist = await UserEmailExist(userViewModel.Email);
            if (!emailExist.Succeeded)
                return emailExist;

            if (userViewModel.UserInfo == null)
                return new IdentityResultViewModel();

            var userInfo = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);

            ApplicationUser userModel = new ApplicationUser
            {
                UserName = userViewModel.Email + Guid.NewGuid().ToString(),

                UserInfo = userInfo,
                Email = userViewModel.Email,
                Active = true,
                EmailConfirmed = true,
                CreatedOnUtc = Extantion.AddUtcTime(),
                UpdatedOnUtc = Extantion.AddUtcTime(),
                CreatedById = currentUserId,
                OdooCustomerId = userViewModel.OdooCustomerId
            };

            IdentityResult result = await _userManager.CreateAsync(userModel, userViewModel.Password);

            if (result.Succeeded)
            {

                //var clientInfo = await GetUserByIdAsync(userModel.Id);
                //if (clientInfo != null)
                //{
                //    var type = OperationType.AddUser;
                //    clientInfo.OperationType = type;
                //    var message = JsonSerializer.Serialize(clientInfo);
                //    await _odooService.SendSQS(message, type);
                //}


                PushLog(Message(CommandResultType.CreationSuccess));

                await _getHeaders.UserHeaders(userModel, false);
                await _roleService.ChangeUserRole(userModel.Id, userViewModel.Role);
            }
            var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
            resultModel.UserId = userModel.Id;
            return resultModel;
        }

        public async Task<IdentityResultViewModel> AddWebUserAsync(RegisterViewModel userViewModel)
        {

            var emailExist = await UserEmailExist(userViewModel.Email);
            if (!emailExist.Succeeded)
                return emailExist;
            var mobileExist = await UserMobileExist(userViewModel.MobileNumber);
            if (!mobileExist.Succeeded)
                return mobileExist;


            var userModel = new ApplicationUser
            {
                UserName = userViewModel.Email + Guid.NewGuid().ToString(),
                Email = userViewModel.Email.ToLower(),
                PasswordHash = userViewModel.Password,
                Active = true,
                EmailConfirmed = false,
                Provider = userViewModel.Provider,
                GoogleAccessToken = userViewModel.GoogleAccessToken,
                IdToken = userViewModel.IdToken,
                CreatedOnUtc = Extantion.AddUtcTime(),
                UpdatedOnUtc = Extantion.AddUtcTime(),
                UserInfo = new UserInfo
                {
                    FullName = userViewModel.FullName,
                    UserType = UserType.User,
                    Mobile = userViewModel.MobileNumber
                },
            };



            IdentityResult result = await _userManager.CreateAsync(userModel, userViewModel.Password);
            if (result.Succeeded)
            {


                //var clientInfo = await GetUserByIdAsync(userModel.Id);
                //if (clientInfo != null)
                //{
                //    var type = OperationType.AddUser;
                //    clientInfo.OperationType = type;
                //    var message = JsonSerializer.Serialize(clientInfo);
                //    await _odooService.SendSQS(message, type);
                //}



                PushLog(Message(CommandResultType.CreationSuccess));

                await _getHeaders.UserHeaders(userModel, false);
                await AddUserToRole(userModel.Id);
            }
            var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
            resultModel.UserId = userModel.Id;
            return resultModel;
        }

        public async Task AddUserToRole(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var roleName = user.UserInfo.UserType.DisplayName();
                    var selectedRoles = await _roleManager.Roles.Where(e => e.Name == roleName).Select(e => e.Name)
                        .AsNoTracking()
                        .ToListAsync();

                    if (selectedRoles.Any())
                    {
                        await _userManager.AddToRolesAsync(user, selectedRoles.ToArray<string>());
                    }
                    else
                    {
                        var createRole = new ApplicationRole
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = roleName,
                            NormalizedName = roleName.ToUpper()
                        };
                        var resultRole = await _roleManager.CreateAsync(createRole);
                        if (resultRole.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(user, createRole.Name);
                        }

                    }
                }

            }
            catch (Exception e)
            {

            }

        }



        public async Task<IdentityResultViewModel> UpdateUserAsync(UpdateDashboardVM userViewModel, string? currentUserId = null)
        {

            var emailExist = await UserEmailExist(userViewModel.Email, userViewModel.Id);
            if (!emailExist.Succeeded)
                return emailExist;

            try
            {
                var user = await GetUserAsync(userViewModel.Id);
                if (user != null && userViewModel.UserInfo != null)
                {
                    var userProfile = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);
                    user.UserInfo = userProfile;
                    user.Email = userViewModel.Email;
                    user.UpdatedById = currentUserId;
                    user.OdooCustomerId = userViewModel.OdooCustomerId;

                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {

                        //var clientInfo = await GetUserByIdAsync(user.Id);
                        //if (clientInfo != null)
                        //{
                        //    clientInfo.CustomerId = user.OdooCustomerId;
                        //    var type = OperationType.EditUser;
                        //    clientInfo.OperationType = type;
                        //    var message = JsonSerializer.Serialize(clientInfo);
                        //    await _odooService.SendSQS(message, type);
                        //}


                        PushLog(Message(CommandResultType.UpdateSuccess));
                        await ResetPassword(user, userViewModel.Password);
                        await _roleService.ChangeUserRole(user.Id, userViewModel.Role);
                    }
                    var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
                    resultModel.UserId = user.Id;
                    return resultModel;
                }

            }
            catch (Exception ex)
            {
            }
            return new IdentityResultViewModel() { Succeeded = false };
        }

        public async Task<UpdateDashboardVM?> GetUserVMAsync(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && e.Active)
                .ProjectTo<UpdateDashboardVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Utilties

        private async Task<ApplicationUser?> GetUserAsync(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && !e.Deleted).FirstOrDefaultAsync();
        }
        public async Task<bool> AnyAsync(string id)
        {
            return await _userManager.Users.AnyAsync(e => e.Id == id && !e.Deleted);
        }
        public async Task<bool> LockUserAsync(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    user.Active = !user.Active;
                    user.UpdatedOnUtc = Extantion.AddUtcTime();

                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        PushLog(Message(user.Active ? CommandResultType.UnLockUserSuccess : CommandResultType.LockUserSuccess));
                    }
                    else
                    {
                        PushLog(Message(user.Active ? CommandResultType.UnLockUserFailed : CommandResultType.LockUserFailed));
                    }

                    return result.Succeeded;
                }
            }
            catch (Exception e)
            {
            }
            return false;

        }

        public async Task ResetPassword(ApplicationUser user, string? password = null)
        {
            if (!String.IsNullOrWhiteSpace(password))
            {
                var userToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                if (!String.IsNullOrWhiteSpace(userToken))
                {
                    await _userManager.ResetPasswordAsync(user, userToken, password);
                }
            }
        }

        async Task<IdentityResultViewModel> UserEmailExist(string email, string? userId = null)
        {
            var identityResultViewModel = new IdentityResultViewModel();
            var errorList = new List<ErrorRequestViewModel>();
            var userMobileIsExist = await _userManager.Users.AsNoTracking().Where(e => (userId == null || e.Id != userId) && (e.Email == email) && !e.Deleted).Select(e => e.Email).FirstOrDefaultAsync();
            if (userMobileIsExist != null)
            {
                identityResultViewModel.Succeeded = false;
                errorList.Add(new ErrorRequestViewModel
                {
                    Code = "Email",
                    Description = "This email already exist!"
                });
                identityResultViewModel.Errors = errorList;
                return identityResultViewModel;
            }
            return new IdentityResultViewModel() { Succeeded = true };
        }

        async Task<IdentityResultViewModel> UserMobileExist(string mobile, string? userId = null)
        {
            var identityResultViewModel = new IdentityResultViewModel();
            var errorList = new List<ErrorRequestViewModel>();
            var userMobileIsExist = await _userManager.Users.AsNoTracking().Where(e => (userId == null || e.Id != userId) && (e.UserInfo.Mobile == mobile) && !e.Deleted).Select(e => e.UserInfo.Mobile).FirstOrDefaultAsync();
            if (userMobileIsExist != null)
            {
                identityResultViewModel.Succeeded = false;
                errorList.Add(new ErrorRequestViewModel
                {
                    Code = "Mobile",
                    Description = "This Mobile Number already exist!"
                });
                identityResultViewModel.Errors = errorList;
                return identityResultViewModel;
            }
            return new IdentityResultViewModel() { Succeeded = true };
        }


        #endregion



        public async Task<bool> ForgetPassword(ForgetPasswordApi model)
        {
            try
            {
                var user = await _userManager.Users
                    .Where(e => e.Email.ToLower() == model.Email.ToLower() && e.Active)
                    .FirstOrDefaultAsync();

                if (user != null)
                {
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var password = Extantion.RNGCharacterMask(8);
                    var resetResult = ResetPassword(user, password);

                    var config = await _configurationService.GetFirstConfigurationAsync();
                    if (config?.DefaultEmail != null && config.EmailSender != null)
                    {
                        var block = await _blockService.GetBlock(BlockType.ForgotPassword);
                        if (block == null || string.IsNullOrWhiteSpace(block.EnName) || string.IsNullOrWhiteSpace(block.EnContent))
                            return false;

                        var emailMessage = block.EnContent.Replace("%password%", password);

                        await _emailSender.SendEmailAsync(
                            host: config.Host,
                            port: config.Port,
                            ssl: config.UseSSL,
                            emailSender: config.EmailSender,
                            password: config.PasswordEmailSender,
                            email: user.Email,
                            subject: block.EnName,
                            message: emailMessage,
                            fromName: block.EnName,
                            fromEmail: config.EmailSender
                        );

                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                // Log or handle exception
            }
            return false;
        }



        public async Task<UserDetailsVM?> GetUserDetailsVM(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && !e.Deleted)
                .ProjectTo<UserDetailsVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersDatatable(JqueryDataTablesParameters table, Roles? role = null)
        {

            try
            {
                IQueryable<ApplicationUser> query = _userManager.Users.Where(e => (role == null || e.UserRoles.Any(c => c.Role.Name == role.Value.ToString()))).AsNoTracking();

                query = SearchOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table.Columns);
                query = SortOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var q = table.Search.Value;
                    query = query.Where(e =>
                        e.Email!.ToLower().Contains(q)
                        ||
                        e.UserInfo.FullName.ToLower().Contains(q) ||
                        e.UserInfo.Mobile.ToLower().Contains(q) ||
                        e.UserInfo.NationalID.ToLower().Contains(q)
                    );
                }
                var size = await query.CountAsync();

                var items = await query
                    .AsNoTracking()
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ProjectTo<UserTableViewModel>(_mapper.ConfigurationProvider)
                    .ToArrayAsync();

                return new JqueryDataTablesPagedResults<UserTableViewModel>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {

            }
            return new JqueryDataTablesPagedResults<UserTableViewModel>
            {
                TotalSize = 0
            };

        }

        public async Task<SelectList> GetSalesSelectList(string? selectedValue = null)
        {
            var sales = await _userManager.Users
                .AsNoTracking()
                .Where(c => c.Active && c.UserRoles.Any(s => s.Role.Name == nameof(Roles.Sales)))
                .Select(c => new
                {
                    c.Id,
                    c.Email
                })
                .ToListAsync();
            return new SelectList(sales, "Id", "Email", selectedValue);
        }






        #region Odoo

        public async Task<OdooUser?> GetUserByIdAsync(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && e.Active && !e.Deleted)
                .ProjectTo<OdooUser>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<UserSettingsVm?> GetUserSettings(string userid)
        {
            var cacheKey = $"UserSettings_{userid}";
            if (_cache.TryGetValue(cacheKey, out UserSettingsVm? model))
            {
                return model;
            }
            var userInfo = await _userManager.Users
                .Include(e => e.LoginInfo)
                .FirstOrDefaultAsync(e => e.Id == userid);

            //check if not null 
            if (userInfo == null)
                return null;

            model = new UserSettingsVm(userInfo);

            _cache.Set(cacheKey, model, HelperMethods.GetCacheEntryOptionMinute(5)); // Cache for 10 minutes

            return model;
        }

        public async Task<bool> UpdateUserSettings(string userId, UserSettingsVm? settings)
        {
            if (string.IsNullOrWhiteSpace(userId) || settings == null)
                return false;

            try
            {
                // Fetch the user with related LoginInfo if available
                var userInfo = await _userManager.Users
                    .Include(e => e.LoginInfo)
                    .FirstOrDefaultAsync(e => e.Id == userId);

                if (userInfo == null)
                    return false;

                // Determine the new language
                var language = Extantion.GetLanguageByType(settings.Language);

                // Update or initialize LoginInfo with the new language
                if (userInfo.LoginInfo == null)
                {
                    userInfo.LoginInfo = new LoginInfo { Language = language };
                }
                else
                {
                    userInfo.LoginInfo.Language = language;
                }

                // Save changes to the user
                var updateResult = await _userManager.UpdateAsync(userInfo);
                if (!updateResult.Succeeded) return updateResult.Succeeded;

                var cacheKey = $"UserSettings_{userId}";
                _cache.Remove(cacheKey);
                return updateResult.Succeeded;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                // Log.Error("Error updating user settings", ex); // Uncomment if a logging framework is available
                return false;
            }


        }

        public async Task<IdentityResultViewModel> LoginUserAPIAsync(LoginApiViewModel model, string language, ApiClient client)
        {
            var identityResultViewModel = new IdentityResultViewModel();


            await _odooTransactionService.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
            {
                Message = $"Enter user login:\n {model.Email}",
            });

            if (!string.IsNullOrEmpty(model.Email))
            {

                ApplicationUser? user = await _userManager.Users
                    .Where(e => e.Active && e.UserInfo != null && e.UserInfo.UserType == UserType.Odoo && !e.Deleted && e.Email.ToLower() == model.Email.ToLower())
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);

                if (user == null)
                {
                    identityResultViewModel.Msg = "user_does_not_exist";
                    return identityResultViewModel;
                }

                if (!user.Active)
                {
                    return identityResultViewModel;
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false).ConfigureAwait(false);
                if (!result.Succeeded)
                {
                    identityResultViewModel.Msg = "Invalid_login_attempt.";
                    return identityResultViewModel;
                }
                await _getHeaders.UserHeaders(user, true);
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                var identity = await GetUserToken(user, client, identityResultViewModel, model.MobileAppId);
                return identity;

            }
            else
            {
                identityResultViewModel.Msg = "enter_vaild_email.";
                return identityResultViewModel;
            }

        }

        private async Task<IdentityResultViewModel> GetUserToken(ApplicationUser? userModel, ApiClient client, IdentityResultViewModel identityResultViewModel, string? mobileAppId = null)
        {
            if (userModel == null)
            {
                identityResultViewModel.Succeeded = false;
                return identityResultViewModel;
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userModel.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("Id", userModel.Id),
                new Claim("FullName", userModel?.UserInfo?.FullName?? ""),
            };

            var accessToken = _tokenService.GenerateAccessToken(claims, client.AccessTokenExpiry);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var _result = new UserReadDto()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
            };

            userModel.LoginInfo ??= new LoginInfo()
            {
                Language = "en"
            };
            userModel.LoginInfo.MobileAppId = mobileAppId;
            userModel.LoginInfo.RefreshToken = refreshToken;
            userModel.LoginInfo.RefreshTokenExpiryUTC = DateTime.UtcNow.AddDays(client.RefreshTokenExpiry).ToSaudiDate();
            await _userManager.UpdateAsync(userModel);

            identityResultViewModel.Succeeded = true;
            identityResultViewModel.Data = _result;

            await _odooTransactionService.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
            {
                IpAddress = userModel.LoginInfo.LoginIPAddress,
                UserId = userModel.Id,
                Message = $"Success Odoo Login :\n  {userModel.Email}",
            });
            return identityResultViewModel;
        }



        #endregion

        #region Gest User
        public async Task<ApplicationUser> EnsureGuestUserAsync(HttpContext context)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user?.UserInfo?.UserType == UserType.Guest)
                    return user;
            }

            const string cookieName = "_GId";

            // Try to get from cookie first
            if (context.Request.Cookies.TryGetValue(cookieName, out var guestUserId))
            {
                var existingGuest = await _userManager.FindByIdAsync(guestUserId);
                if (existingGuest != null && existingGuest.UserInfo.UserType == UserType.Guest)
                {
                    await _signInManager.SignInAsync(existingGuest, isPersistent: true);
                    return existingGuest;
                }
            }

            var fakeEmail = $"guest_{Guid.NewGuid():N}@temp.com";
            var guestUser = new ApplicationUser
            {
                UserName = fakeEmail,
                Email = fakeEmail,
                Active = true,
                CreatedOnUtc = Extantion.AddUtcTime(),
                UpdatedOnUtc = Extantion.AddUtcTime(),
                UserInfo = new UserInfo
                {
                    FullName = "Guest User",
                    UserType = UserType.Guest
                }
            };

            var result = await _userManager.CreateAsync(guestUser);
            if (!result.Succeeded)
                throw new Exception("Failed to create guest user: " + string.Join(", ", result.Errors));

            await AddUserToRole(guestUser.Id);

            // Set persistent cookie
            context.Response.Cookies.Append(cookieName, guestUser.Id, new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(60),
                IsEssential = true
            });

            await _signInManager.SignInAsync(guestUser, isPersistent: true);
            return guestUser;
        }
        #endregion


    }

}