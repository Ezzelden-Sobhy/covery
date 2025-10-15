using Application.Service.Interface;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.ManageViewModels;
using Domain.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Application.DTO.Order;
using Data.Service;
using Domain.Models.ManageUser;
using Domain.Models.Order.Return;

namespace Front.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserFavoriteService _userFavoriteService;
        private readonly IUserService _userService;
        private readonly INationalityService _nationalityService;
        private readonly ICustomNotificationService _notificationService;
        private readonly IUserAddressService _userAddressService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICityService _cityService;
        private readonly IOrderService _orderService;
        private readonly IReturnOrderService _returnOrderService;
        private readonly IOdooService _odooService;
        private readonly IConfigurationService _configurationService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(IHttpContextAccessor httpContextAccessor, IUserFavoriteService userFavoriteService,
            UserManager<ApplicationUser> userManager, IUserService userService,
            SignInManager<ApplicationUser> signInManager, INationalityService nationalityService,
            ICustomNotificationService notificationService, IUserAddressService userAddressService,
            ICityService cityService,
            IOrderService orderService, IConfigurationService configurationService, IOdooService odooService, IReturnOrderService returnOrderService)
        {
            _httpContextAccessor = httpContextAccessor;
            _userFavoriteService = userFavoriteService;
            _userManager = userManager;
            _userService = userService;
            _signInManager = signInManager;
            _nationalityService = nationalityService;
            _notificationService = notificationService;
            _userAddressService = userAddressService;
            _cityService = cityService;
            _orderService = orderService;
            _configurationService = configurationService;
            _odooService = odooService;
            _returnOrderService = returnOrderService;
        }


        #region Profile

        public async Task<IActionResult> Index(string language)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");


            var userVM = await _userService.GetUserVMAsync(user.Id);

            if (userVM == null)
                return NotFound();
            ViewBag.Nationalities =
                await _nationalityService.GetSelectListAsync(userVM.UserInfo?.NationalityId, language, false);

            return View(userVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(UpdateDashboardVM userLightVM, string? language = "en")
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _userService.UpdateUserAsync(userLightVM);


                    if (result.Succeeded)
                    {
                        var userInfo = await _userManager.FindByIdAsync(result.UserId);

                        if (userInfo != null)
                        {
                            var addOdooCustomer = await _odooService.SendCustomerToOdoo(new ApplicationUser()
                            {
                                Email = userLightVM.Email,
                                UserInfo = new UserInfo()
                                {
                                    Mobile = userLightVM.UserInfo?.Mobile,
                                    FullName = userLightVM.UserInfo?.FullName,
                                },
                            });
                            if (addOdooCustomer is { result: true, data.Data: not null })
                            {
                                userInfo.OdooCustomerId = addOdooCustomer.data.Data.OdooCustomerId ?? 0;
                            }

                            await _userManager.UpdateAsync(userInfo);
                            await _signInManager.SignInAsync(userInfo, isPersistent: false);
                        }


                        TempData["SuccessMessage"] = language == "ar"
                            ? "تم تحديث الملف الشخصي بنجاح!"
                            : "Profile updated successfully!";
                        return RedirectToAction("Index", "Profile", new { language });
                    }
                    else
                    {
                        ModelState.AddModelError("ErrorMessage", "Somthing went wrong.");
                        return View(userLightVM);
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                }
            }

            ViewBag.Nationalities =
                await _nationalityService.GetSelectListAsync(userLightVM.UserInfo.NationalityId, language, false);

            return View(userLightVM);
        }

        #endregion

        #region Notification

        public async Task<IActionResult> Notification(string language, int page = 1, int pageSize = 10)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            var result = await _notificationService.GetUserNotificationsAsync(userId, language, page, pageSize);

            ViewBag.PageSize = pageSize;
            ViewBag.Count = result.TotalItemCount;
            ViewBag.Language = language;

            return View(result);
        }

        #endregion

        #region Addresses

        [HttpGet]
        public async Task<IActionResult> Addresses()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            var result = await _userAddressService.GetAllAsync(userId);

            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Addresses(UserAddressVM userAddressVM)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            userAddressVM.UserId = userId;

            if (ModelState.IsValid)
            {
                var result = await _userAddressService.AddAsync(userAddressVM);
                if (result)
                {
                    if (!userAddressVM.IsCheckOut)
                    {
                        return RedirectToAction("Addresses", new { userAddressVM.Language });
                    }
                    else
                    {
                        return RedirectToAction("Index", "checkout", new { userAddressVM.Language });
                    }
                }
            }

            if (!userAddressVM.IsCheckOut)
            {
                return RedirectToAction("Addresses", new { userAddressVM.Language });
            }
            else
            {
                return RedirectToAction("Index", "checkout", new { userAddressVM.Language });
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUserAddresses(int id, string language = "en")
        {
            if (id <= 0)
                return NotFound();

            var result = await _userAddressService.GetAsync(id);

            if (language == "ar")
                return PartialView("_EditAddresses.ar", result);


            return PartialView("_EditAddresses", result);
        }

        [HttpPost("Profile/UpdateAddress")]
        public async Task<IActionResult> UpdateAddress(UserAddressVM model)
        {
            if (!ModelState.IsValid)
                return Json(new
                {
                    success = false, errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            model.UserId = userId;
            var result = await _userAddressService.UpdateAsync(model);
            if (result)
                return Json(new { success = true });

            return Json(new { success = false, message = "Failed to update address." });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveAddresses(int Id)
        {
            var result = await _userAddressService.DeleteAsync(Id);
            return RedirectToAction("Addresses");
        }

        [HttpGet]
        public async Task<IActionResult> GetCities(int stateId)
        {
            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(stateId, language: "en");
            return PartialView("_Cities");
        }

        [HttpGet]
        public async Task<IActionResult> GetCitiesByStatId(int stateId, int? cityId = null, string? language = "en")
        {
            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(stateId, cityId, language);
            return PartialView("_Cities");
        }

        [HttpGet]
        public async Task<IActionResult> GetEditCitiesByStatId(int stateId, int? cityId = null, string? language = "en")
        {
            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(stateId, cityId, language);
            return PartialView("_CitiesEdit");
        }

        #endregion

        #region ChangePassword

        public async Task<IActionResult> ChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, string language)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");

            var changePasswordResult =
                await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                AddErrors(changePasswordResult);
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            string redirectUrl = language == "ar" ? "/ar/Home" : "/en/Home";
            return Redirect(redirectUrl);
        }

        #endregion

        #region Favorites

        public async Task<IActionResult> Favorites(string? language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            var result = await _userFavoriteService.GetFavoriteDtosAsync(userId, language);

            return View(result);
        }

        #endregion

        #region Settings

        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            var result = await _userService.GetUserSettings(userId);

            return View(result);
        }


        [HttpPost]
        public async Task<IActionResult> Settings(UserSettingsVm model)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return View();
                if (!ModelState.IsValid) return View(model);
                var result = await _userService.UpdateUserSettings(userId, model);
                if (result)
                {
                    return RedirectToAction("Settings", new { language = Extantion.GetLanguageByType(model.Language) });
                }

                return View(model);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        #endregion

        #region Order

        public async Task<IActionResult> Orders(string language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return View();

            var result = await _orderService.GetMyOrdersAsync(userId, language);
            
            return View(result);
        }


        public async Task<IActionResult> TrackOrder(int orderId, string language = "en")
        {
            var orderDetails = await _orderService.GetOrderDetailsAsync(orderId);
            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
            return View(orderDetails);
        }


        public async Task<IActionResult> ReturnOrder(int orderId, string language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            var orderDetails = await _orderService.GetOrderDetailsForReturnAsync(orderId,language, userId:userId);
            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
            return View(orderDetails);
        }

        [HttpPost]
        public async Task<IActionResult> ReturnOrder(int orderId, IFormCollection form, string language = "en")
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return NotFound("page not found!");
                }

                if (!int.TryParse(form["OrderId"], out orderId))
                    return BadRequest();

                const string prefix = "productCount_";

                var orderItems = await _orderService.GetOrderDetailsForReturnAsync(orderId);
                var returnOrderItems = new List<ReturnOrderItem>();
                LoadFromForm(form, prefix, returnOrderItems, orderItems.Items.ToList());

                var returnOrder = new ReturnOrder
                {
                    OrderId = orderId,
                    Status = Config.ReturnStatus,
                    Items = returnOrderItems,
                };

                var result = await _returnOrderService.ReturnRequest(orderId, userId, returnOrder);
                if (result)
                {
                    TempData["ErrorMessage"] = "successRequest";

                    return RedirectToAction("ReturnOrder", new { orderId, language = language });
                }

                TempData["ErrorMessage"] = "failedToRequest";
                return RedirectToAction("ReturnOrder", new { orderId, language = language });
            }
            catch
            {
                TempData["ErrorMessage"] = "failedToRequest";
            }
            return RedirectToAction("ReturnOrder", new { orderId, language = language });

        }
        
        
        public async Task<IActionResult> ReturnOrderStatus(int orderId, int itemId, string language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var orderDetails = await _returnOrderService.GetReturnOrderLineDetailsAsync(orderId, itemId, userId, language);
            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
            return View(orderDetails);
        }
        
        
        

        private void LoadFromForm(IFormCollection form, string prefix, List<ReturnOrderItem> returnOrderItems, List<OrderItemDto> items)
        {
            foreach (var kvp in form)
            {
                var key = kvp.Key;
                if (!key.StartsWith(prefix, StringComparison.Ordinal))
                    continue;

                var idPart = key.Substring(prefix.Length);
                if (!int.TryParse(idPart, out var productId))
                    continue;

                var qtyStr = kvp.Value.ToString();
                if (!int.TryParse(qtyStr, out var qty) || qty <= 0)
                    continue;

                var orderItem = items.FirstOrDefault(x => x.ProductId == productId);
                returnOrderItems.Add(new ReturnOrderItem
                {
                    OrderItemId = productId,
                    Quantity = (orderItem?.Quantity ?? 0 ),
                    QuantityRequested = qty,
                    QuantityApproved = 0,
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CancelOrder(int orderId, OrderStatus orderStatus, string language = "en")
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                await _orderService.UpdateStatusAsync(orderId, userId, orderStatus);

                return RedirectToAction("Orders", new { language = language });
            }
            catch
            {
                return Json(new { error = "Internal Server Error" });
            }
        }

        #endregion


        public IActionResult Payment()
        {
            return View();
        }


        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}