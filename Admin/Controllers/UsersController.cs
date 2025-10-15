using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.LoginsHistory;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using Domain.Models.ManageUser;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin) , nameof(Roles.Editor))]
    public class UsersController : LoggedControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly ILogService _logService;
        private readonly INationalityService  _nationalityService;
        private readonly ILoginHistoryService _loginHistoryService;
        private readonly IOdooService _odooService;
        private readonly IConfigurationService _configurationService;

        public UsersController(IUserService userService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IRoleService roleService, ILogService logService, ILoginHistoryService loginHistoryService, INationalityService nationalityService, IOdooService odooService, IConfigurationService configurationService)
            : base(userService, mediator, httpContext, userManager)
        {
            _userService = userService;
            _roleService = roleService;
            _logService = logService;
            _loginHistoryService = loginHistoryService;
            _nationalityService = nationalityService;
            _odooService = odooService;
            _configurationService = configurationService;
        }


        #region
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _userService.GetUsersTable(param);

                return new JsonResult(new JqueryDataTablesResult<UserTableViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }

        public async Task<IActionResult> UsersExcel()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetUsersTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<UserTableViewModel>(results.Items, "Users", "Users");
        }

        public async Task<IActionResult> UsersPrintTable()
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetUsersTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return PartialView("_UsersPrintTable", results.Items);
        }

        #endregion



        #region Dashboard Users

        public async Task<IActionResult> Index()
        {
            ViewData["EnableSQSBTN"] = await _configurationService.SendDateToOdooManually();

            return View(new UserTableViewModel());
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync();

            ViewBag.Nationalities = await _nationalityService.GetSelectListAsync(null , "en" , true);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterDashboardVM model)
        {
            if (ModelState.IsValid)
            {

                model.OdooCustomerId = 0;
                var addOdooCustomer = await _odooService.SendCustomerToOdoo(new ApplicationUser()
                {
                    Email = model.Email,
                    UserInfo = new UserInfo()
                    {
                        Mobile = model.UserInfo.Mobile,
                        FullName = model.UserInfo.FullName,
                    }
                });
                if (addOdooCustomer is { result: true, data.Data: not null })
                {
                    model.OdooCustomerId = addOdooCustomer.data.Data.OdooCustomerId ?? 0;
                }
              
                var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _userService.AddDashboardUserAsync(model, currentUserId: currentUserId);

                if (result.Succeeded)
                {

                    return RedirectToAction(nameof(Index));
                }

                AddErrors(result);
            }
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(model.Role);
            ViewBag.Nationalities = await _nationalityService.GetSelectListAsync(model.UserInfo.NationalityId, "en", true);

            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var user = await _userService.GetUserVMAsync(id);
            if (user == null)
            {
                return NotFound();

            }
            var userRoles = await _roleService.GetUserRoles(id);
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(userRoles);
            ViewBag.Nationalities = await _nationalityService.GetSelectListAsync(user.UserInfo.NationalityId, "en", true);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UpdateDashboardVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var user = await _userService.GetUserVMAsync(id);

                    var addOdooCustomer = await _odooService.SendCustomerToOdoo(new ApplicationUser()
                    {
                        Email = model.Email,
                        UserInfo = new UserInfo()
                        {
                            Mobile = model.UserInfo.Mobile,
                            FullName = model.UserInfo.FullName,
                        },
                        OdooCustomerId = user?.OdooCustomerId
                    });
                    if (addOdooCustomer is { result: true, data.Data: not null })
                    {
                        model.OdooCustomerId = addOdooCustomer.data.Data.OdooCustomerId ?? 0;
                    }
                    var result = await _userService.UpdateUserAsync(model, currentUserId: currentUserId);

                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    AddErrors(result);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsUserExist(model.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(model.Role);
            ViewBag.Nationalities = await _nationalityService.GetSelectListAsync(model.UserInfo.NationalityId, "en", true);

            return View(model);
        }

        #endregion
        public async Task<IActionResult> SendSQS()
        {
            await _odooService.PushSQSNotification(OperationType.PushUserSQS);
            return RedirectToAction(nameof(Index));
        }


        #region Utilities

        private void AddErrors(IdentityResultViewModel result)
        {
            if (result.Errors != null)
                foreach (var error in result.Errors.Where(e => e.Description != null))
                {
                    if (error.Description != null)
                        ModelState.AddModelError(error.Code, error.Description);
                }
        }

        public async Task<bool> IsUserExist(string id)
        {
            return await _userService.AnyAsync(id);
        }
        public async Task<JsonResult> SwitchActivity(string? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _userService.LockUserAsync(id);
            return Json(result ? "Success" : "Failed");
        }


        #endregion

    }
}
