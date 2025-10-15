using Application.Service.Interface;
using Application.ViewModels.AccountViewModels;
using Domain.Models;
using IoC;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.JsonWebTokens;
using reCAPTCHA.AspNetCore;
using System.Security.Claims;


namespace Admin.Controllers
{
    //[RequiredRoles(new string[] { "Admin", "Editor", "Manage Users" })]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IHttpContextAccessor _httpContext;
        private readonly ITokenService _tokenService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            IStringLocalizer<SharedResource> localizer,  IHttpContextAccessor httpContext, ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _localizer = localizer;
            _httpContext = httpContext;
            _tokenService = tokenService;
        }

        [TempData]
        public string ErrorMessage { get; set; }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null,string? password = null, string? hash = null)
        {
           

            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var model = new LoginViewModel
            {
                //ReturnUrl = returnUrl,
                //ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList()
            };

            ViewData["ReturnUrl"] = returnUrl;


            return View(model);
        }

        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> CreateUser()
        //{
        //    await _roleManager.CreateAsync(new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = "Admin" });
        //    await _roleManager.CreateAsync(new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = "Editor" });

        //    await _userService.AddDashboardUserAsync(new RegisterDashboardVM
        //    {
        //        Email = "info@coveryegypt.com",
        //        UserInfo = new UserInfoVM()
        //        {
        //            Mobile = "01122361139",
        //            FullName = "Ezzelden Sophy",
        //            BirthDay = DateTime.UtcNow,
        //            UserType = UserType.Dashboard
        //        },
        //        Password = "e24528179###",
        //        ConfirmPassword = "e24528179###",
        //        Role = new List<string>()
        //        {
        //            "Admin"
        //        }
        //    });
          


        //    return RedirectToAction("Login");
        //}


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {

            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = await _userManager.Users.Where(e => e.Active && e.Deleted != true && e.Email.ToLower() == model.Email.ToLower()).Include(e=>e.UserInfo).FirstOrDefaultAsync();
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {

                        var claims = new[]
                        {
                            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                            new Claim("UserId", user.Id),
                            new Claim("FullName", user?.UserInfo?.FullName?? user.Email),
                            new Claim("Mobile", user.UserInfo.Mobile),
                            new Claim(ClaimTypes.NameIdentifier, user.Id),
                            new Claim(ClaimTypes.Email, user.Email)
                        };

                        var accessToken = _tokenService.GenerateAccessToken(claims, 1000);

                        _httpContext.HttpContext?.Response.Cookies.Append("jwt", accessToken, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true, // Set to true if using HTTPS
                            Expires = DateTime.Now.AddMinutes(1000),
                            SameSite = SameSiteMode.Lax, // Allow cross-site requests
                            Domain = ".coveryegypt.com", // Main domain
                            Path = "/", // Ensure the cookie is available to all paths
                            IsEssential = true,
                        });

                        user.JWT = accessToken;

                        await _userManager.UpdateAsync(user);
                        return RedirectToAction("Index", "Home");
                    }
                    if (result.IsLockedOut)
                    {
                        return RedirectToAction(nameof(Lockout));
                    }

                    else
                    {
                        ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."]);
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."]);
                    return View(model);
                }

            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }



        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> validate_token()
        {
            var jwtToken = string.IsNullOrEmpty(HttpContext.Request.Headers["jwt"]) ? "" : HttpContext.Request.Headers["jwt"].ToString();
            var tokenExist = _tokenService.GetPrincipalFromExpiredToken(jwtToken);
            if (tokenExist == null)
            {
                return Unauthorized();
            }
            else
            {
                var id = tokenExist.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value;
                var email = tokenExist.Claims.FirstOrDefault(e => e.Type == ClaimTypes.Email)?.Value;
           
                var userExist = await _userManager.Users.Where(e => e.Id == id && e.JWT != null && e.JWT == jwtToken && e.Active && e.Email.ToLower() == email.ToLower())
                    .AnyAsync();
                if (userExist)
                {
                    return Ok();

                }
                return Unauthorized();
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Lockout()
        {

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.JWT = null;
                await _userManager.UpdateAsync(user);
                HttpContext.Session.Clear();

                RemoveJWTCookies();
                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            }

            return RedirectToAction("Login");
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var user = await _userManager.GetUserAsync(User);
            user.JWT = null;
            await _userManager.UpdateAsync(user);
            RemoveJWTCookies();
            HttpContext.Session.Clear();
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Login", "Account");

            //return RedirectToAction(nameof(HomeController.Index), "Home");
            
        }
        private void RemoveJWTCookies()
        {
            _httpContext.HttpContext?.Response.Cookies.Append("jwt", "", new CookieOptions
            {

                Expires = DateTime.Now.AddDays(-1),
                HttpOnly = true,
                Secure = true, // Set to true if using HTTPS
                SameSite = SameSiteMode.Lax, // Allow cross-site requests
                Domain = "coveryegypt.com", // Main domain
                Path = "/", // Ensure the cookie is available to all paths
                IsEssential = true,
            });

        }
    }
}
