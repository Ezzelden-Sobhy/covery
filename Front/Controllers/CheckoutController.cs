using Application.DTO.Order;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.ManageUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Front.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfigurationService _configurationService;
        private readonly ICartService _cartService;
        private readonly IUserAddressService _userAddressService;
        private readonly IOrderService _orderService;
        private readonly ICouponCodeService _couponCodeService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOTPService _otpService;
        private readonly IEmailService _emailService;
        private readonly ISMSMisrService _smsService;

        public CheckoutController(IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager, ICartService cartService, IConfigurationService configurationService, ICouponCodeService couponCodeService, IOrderService orderService, IUserAddressService userAddressService, IEmailService emailService, ISMSMisrService sMSMisrService, IOTPService oTPService)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _cartService = cartService;
            _configurationService = configurationService;
            _couponCodeService = couponCodeService;
            _orderService = orderService;
            _userAddressService = userAddressService;
            _emailService = emailService;
            _smsService = sMSMisrService;
            _otpService = oTPService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
            var order = await _orderService.GetOrderAsync(userId, language);

            var addresses = await _userAddressService.GetAllAsync(userId);
            ViewBag.UserAddresses = addresses;

            return View(order);
        }

        #region Order

        [HttpPost]
        public async Task<IActionResult> CreateOrderFromCart(int cartId, string language = "en")
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return RedirectToAction("Login", "Account");

                var result = await _orderService.CreateOrderFromCartAsync(userId, cartId);

                if (result.Result == ResponseStatus.Success.ToString())
                {
                    return RedirectToAction(nameof(Index), new { language });
                }
                else
                {
                    TempData["ErrorMessage"] = result.Msg;
                    return RedirectToAction("Index", "Cart", new { language });
                }
            }
            catch (Exception ex)
            {

                TempData["ErrorMessage"] = "An unexpected error occurred. Please try again.";
                return RedirectToAction("Index", "Cart", new { language });
            }
        }

        #region verify Adding Address While Checkout

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateOTPForAddress([FromBody] OtpRequestModel request)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Json(new { success = false, message = "User not authenticated." });

                if (string.IsNullOrWhiteSpace(request.Method) || (request.Method != "mobile" && request.Method != "email"))
                    return Json(new { success = false, message = "Invalid verification method." });

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new { success = false, message = "User not found." });

                var (canAttempt, errorMessage, minutesLeft) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
                if (!canAttempt)
                {
                    return Json(new { success = false, message = errorMessage, minutesLeft });
                }

                if (request.Method == "mobile")
                {
                    if (string.IsNullOrWhiteSpace(request.MobileNumber))
                        return Json(new { success = false, message = "No mobile number provided in the address form." });
                }
                else if (request.Method == "email")
                {
                    if (string.IsNullOrWhiteSpace(request.Email))
                        return Json(new { success = false, message = "No email provided in the address form." });
                }

                // Generate OTP
                var code = await _otpService.GenerateOTPAsync(userId, OTPFor.Register);
                if (code == null)
                {
                    return Json(new { success = false, message = "Failed to generate OTP. Please try again later." });
                }

                // Send OTP
                bool sent = false;
                string successMessage = "";

                if (request.Method == "mobile")
                {
                    sent = await _smsService.SendOTPViaSMSAsync(request.MobileNumber, code);
                    successMessage = "OTP has been sent to your mobile number.";
                }
                else if (request.Method == "email")
                {
                    await _emailService.SendOTPEmail(request.Email, code);
                    sent = true;
                    successMessage = "OTP has been sent to your email address.";
                }

                if (sent)
                {
                    return Json(new { success = true, message = successMessage });
                }

                return Json(new { success = false, message = "Failed to send OTP. Please try again later." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An unexpected error occurred. Please try again." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendOTPForAddress([FromBody] OtpRequestModel request)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Json(new { success = false, message = "User not authenticated." });

                if (string.IsNullOrWhiteSpace(request.Method) || (request.Method != "mobile" && request.Method != "email"))
                    return Json(new { success = false, message = "Invalid verification method." });

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new { success = false, message = "User not found." });

                var (canAttempt, errorMessage, minutesLeft) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
                if (!canAttempt)
                {
                    return Json(new { success = false, message = errorMessage, minutesLeft });
                }

                // Validate contact method from request
                if (request.Method == "mobile")
                {
                    if (string.IsNullOrWhiteSpace(request.MobileNumber))
                        return Json(new { success = false, message = "No mobile number provided in the address form." });
                }
                else if (request.Method == "email")
                {
                    if (string.IsNullOrWhiteSpace(request.Email))
                        return Json(new { success = false, message = "No email provided in the address form." });
                }

                // Generate OTP
                var code = await _otpService.GenerateOTPAsync(userId, OTPFor.Register);
                if (code == null)
                {
                    return Json(new { success = false, message = "Failed to generate OTP. Please try again later." });
                }

                // Send OTP
                bool sent = false;
                string successMessage = "";

                if (request.Method == "mobile")
                {
                    sent = await _smsService.SendOTPViaSMSAsync(request.MobileNumber, code);
                    successMessage = "A new OTP has been sent to your mobile number.";
                }
                else if (request.Method == "email")
                {
                    await _emailService.SendOTPEmail(request.Email, code);
                    sent = true;
                    successMessage = "A new OTP has been sent to your email address.";
                }

                if (sent)
                {
                    return Json(new { success = true, message = successMessage });
                }

                return Json(new { success = false, message = "Failed to send OTP. Please try again later." });
            }
            catch (Exception ex)
            {
                // Log exception if possible
                return Json(new { success = false, message = "An unexpected error occurred. Please try again." });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOTPForAddress(string code)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Json(new { success = false, message = "User not authenticated." });

                if (string.IsNullOrWhiteSpace(code))
                    return Json(new { success = false, message = "Please enter the OTP code." });

                var isValid = await _otpService.VerifyRegisterOTPAsync(userId, code, OTPFor.Register);

                if (isValid)
                {
                    return Json(new { success = true, message = "OTP verified successfully." });
                }

                // Check if user is now locked out after failed attempt
                var (canAttempt, errorMessage, minutesLeft) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
                if (!canAttempt)
                {
                    return Json(new { success = false, message = errorMessage, minutesLeft });
                }

                return Json(new { success = false, message = "Invalid or expired OTP. Please try again." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An unexpected error occurred. Please try again." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(UserAddressVM userAddressVM)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId == null)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = "User not authenticated." });
                    return RedirectToAction("Index", new { userAddressVM.Language });
                }

                var enableVerification = await _configurationService.GetEnableVerificationAsync();
                var otpVerified = Request.Form["OtpVerified"].ToString() == "true";
                var verificationMethodStr = Request.Form["VerificationMethod"].ToString();

                if (otpVerified && !string.IsNullOrEmpty(verificationMethodStr))
                {
                    ApplicationUser? user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        if (verificationMethodStr == "email")
                        {
                            user.EmailConfirmed = true;
                            user.Email ??= userAddressVM.Email;
                        }
                        else if (verificationMethodStr == "mobile")
                        {
                            user.UserInfo ??= new UserInfo();
                            user.UserInfo.ConfirmedMobile = true;
                            user.UserInfo.Mobile ??= userAddressVM.MobileNumber;
                        }
                        await _userManager.UpdateAsync(user);
                    }
                }

                if (userAddressVM.IsCheckOut && enableVerification && !otpVerified)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = "Address verification required." });
                    return RedirectToAction("Index", new { userAddressVM.Language });
                }

                userAddressVM.UserId = userId;

                if (!ModelState.IsValid)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        var errors = ModelState.ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToList()
                        );
                        return Json(new { success = false, message = "Validation failed.", errors });
                    }
                    return RedirectToAction("Index", new { userAddressVM.Language });
                }

                var result = await _userAddressService.AddAsync(userAddressVM);
                if (!result)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = "Failed to add address due to server error." });
                    return RedirectToAction("Index", new { userAddressVM.Language });
                }

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, message = "Address added successfully." });

                return RedirectToAction("Index", new { userAddressVM.Language });
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index", new { userAddressVM.Language });
            }
        }

        #endregion

        [HttpPost]
        public async Task<JsonResult> AddAddressToOrder([FromBody] UpdateOrderAddressRequest request)
        {
            if (request.OrderId == 0 || request.UserAddressId == 0)
            {
                return new JsonResult(new { status = false, message = "Invalid OrderId or UserAddressId." });
            }

            var user = await _userManager.GetUserAsync(User);
            var result = await _orderService.AddAddressToOrderAsync(request.OrderId, request.UserAddressId, user.Id);

            if (!result.IsSuccess)
            {
                return new JsonResult(new { status = false, message = result.Message });
            }

            var order = await _orderService.GetUserOrderAsync(user.Id, request.OrderId);
            var data = new
            {
                deliveryCharge = order.DeliveryPrice,
                grandTotal = order.GrandTotal
            };

            return new JsonResult(new { status = true, data = data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ConfirmOrder(OrderConfirmationRequest request)
        {
            try
            {
                if (request.OrderId == 0 || request.AddressId == 0)
                    return RedirectToAction("Index", "Failed", new { language = "en" });

                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                ResponseModel? result = await _orderService.ConfirmOrderAsync(request.OrderId, request.AddressId, request.PaymentType, request.Language, userId);

                if (result.Result == ResponseStatus.Success.ToString())
                {
                    TempData["ConfirmedOrderId"] = request.OrderId;
                    if (!string.IsNullOrEmpty(result.Link))
                    {
                        return Redirect(result.Link);
                    }
                    return RedirectToAction("Index", "Success", new { language = request.Language });
                }
                else
                {
                    TempData["ErrorMessage"] = result.Msg;
                    return RedirectToAction("Index", "Failed", new { language = request.Language });
                }
            }
            catch (Exception)
            {
                return RedirectToAction("Index", "Failed", new { language = request.Language });
            }
        }


        #endregion

        #region Coupon 


        [HttpPost]
        public async Task<JsonResult> ActivateCoupon(int orderId, string code)
        {
            var user = await _userManager.GetUserAsync(User);

            var result = await _couponCodeService.ActivateCouponCode(code, user.Id, orderId);
            if (result.Succeeded == false)
                return new JsonResult(new { status = false, message = result.Msg });

            var order = await _orderService.GetByIdAndClient(orderId, user.Id);

            var data = new
            {
                subtotal = order.Subtotal,
                discountAmount = order.DiscountAmount,
                totalPriceAfterDiscount = order.TotalPriceAfterDiscount,
                vat = order.VAT,
                grandTotal = order.GrandTotal
            };

            return new JsonResult(new { status = true, data = data });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> RemoveCoupon(int orderId)
        {
            var user = await _userManager.GetUserAsync(User);

            var result = await _couponCodeService.RemoveCouponCode(user.Id, orderId);
            if (!result.Succeeded)
                return Json(new { status = false, message = result.Msg });

            var order = await _orderService.GetByIdAndClient(orderId, user.Id);

            var data = new
            {
                subtotal = order.Subtotal,
                discountAmount = order.DiscountAmount,
                totalPriceAfterDiscount = order.TotalPriceAfterDiscount,
                vat = order.VAT,
                grandTotal = order.GrandTotal
            };

            return Json(new { status = true, data = data });
        }

        #endregion

    }



}

