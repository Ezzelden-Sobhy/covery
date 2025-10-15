using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Cart;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Front.Controllers
{
    public class CartController : Controller
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfigurationService  _configurationService;
        private readonly ICartService  _cartService;
        private readonly ICouponCodeService   _couponCodeService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;

        public CartController(IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager, ICartService cartService, IConfigurationService configurationService, ICouponCodeService couponCodeService, IUserService userService)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _cartService = cartService;
            _configurationService = configurationService;
            _couponCodeService = couponCodeService;
            _userService = userService;
        }

        public async Task<IActionResult> Index(string? language = "en")
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.enableOrder = await _configurationService.EnableOrderAsync();
            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);

            var myCart = await _cartService.GetMyCart(userId, language);
            return View(myCart); 
        }

        #region Update Quantity

        [HttpPost]
        public async Task<IActionResult> Plus(int cartItemId)
        {
            var result = await _cartService.PlusAsync(cartItemId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Minus(int cartItemId)
        {
            var result = await _cartService.MinusAsync(cartItemId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int Id)
        {
            var result = await _cartService.RemoveAsync(Id);
            return RedirectToAction(nameof(Index));
        }

        #endregion



        #region Cart
        public async Task<IActionResult> UpdateCartCount()
        {
            var count = await _cartService.GetCartCount(); 
            HttpContext.Session.SetInt32("SessionCart", count); 
            return PartialView("_CartCount", count);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] CartAddViewModel model)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (string.IsNullOrEmpty(userId))
                {
                    var guestUser = await _userService.EnsureGuestUserAsync(_httpContextAccessor.HttpContext);
                    userId = guestUser.Id;
                }

                if (!ModelState.IsValid)
                    return Json("InvalidData");

                model.UserId = userId;
                var result = await _cartService.AddToCartAsync(model.ProductId, model.Quantity, model.selectedAttributeValues, model.UserId, model.language);

                if (result.Result == ResponseStatus.Success.ToString())
                {
                    return Json(result); 
                }

                return Json(result); 
            }
            catch (Exception ex)
            {
                return Json("Failed");
            }
        }

        #endregion


        #region Coupon 


        [HttpPost]
        public async Task<JsonResult> ActivateCoupon(int cartId, string code)
        {
            var user = await _userManager.GetUserAsync(User);

            var result = await _couponCodeService.ActivateCouponCode(code, user.Id, cartId);
            if (result.Succeeded == false)
                return new JsonResult(new { status = false, message = result.Msg });

            var cart = await _cartService.GetByIdAndClient(cartId , user.Id);

            var data = new
            {
                subtotal = cart.Subtotal,
                discountAmount = cart.DiscountAmount,
                totalPriceAfterDiscount = cart.TotalPriceAfterDiscount,
                vat = cart.VAT,
                grandTotal = cart.GrandTotal
            };

            return new JsonResult(new { status = true, data = data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> RemoveCoupon(int cartId)
        {
            var user = await _userManager.GetUserAsync(User);

            var result = await _couponCodeService.RemoveCouponCode(user.Id, cartId);
            if (!result.Succeeded)
                return Json(new { status = false, message = result.Msg });

            var cart = await _cartService.GetByIdAndClient(cartId, user.Id);

            var data = new
            {
                subtotal = cart.Subtotal,
                discountAmount = cart.DiscountAmount,
                totalPriceAfterDiscount = cart.TotalPriceAfterDiscount,
                vat = cart.VAT,
                grandTotal = cart.GrandTotal
            };

            return Json(new { status = true, data = data });
        }


        #endregion







    }
}