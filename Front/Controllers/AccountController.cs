using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.ManageUser;
using IoC;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Text;

namespace Front.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IUserService _userService;
        private readonly IOdooService _odooService;
        private readonly IOTPService _otpService;
        private readonly IGuestUserService _guestUserService;
        private readonly IEmailService _emailService;
        private readonly ISMSMisrService _smsService;
        private readonly IConfigurationService _configuration;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IStringLocalizer<SharedResource> localizer, IUserService userService, IOdooService odooService, IOTPService oTPService, IGuestUserService guestUserService, IEmailService emailService, ISMSMisrService smsService, IConfigurationService configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
            _userService = userService;
            _odooService = odooService;
            _otpService = oTPService;
            _guestUserService = guestUserService;
            _emailService = emailService;
            _smsService = smsService;
            _configuration = configuration;
        }

        #region Login
        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null, string? language = "en")
        {
            ViewData["Title"] = _localizer["Login"];
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            LoginViewModel model = new LoginViewModel
            {
                ReturnUrl = returnUrl,
            };


            return View(model);
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null, string? language = "en")
        {

            model.ReturnUrl = returnUrl;
            if (ModelState.IsValid)
            {
                var email = model.Email.ToLower();
                var user = await _userManager.Users.Where(e => e.Active && !e.Deleted && e.Email.ToLower() == email).FirstOrDefaultAsync();
                if (user != null)
                {
                    var userLanguage = user?.LoginInfo?.Language ?? language;
                    await _userManager.UpdateAsync(user);

                    // Check if user is migrated and it’s their first login
                    if (user.IsMigrated && user.FirstTimeLogin && user.Email is not null)
                    {
                        // Generate and send OTP To Email
                        var sended = await _otpService.GenerateAndSendOTPAsync(user, OTPFor.Login);
                        if (!sended)
                        {
                            ModelState.AddModelError("ErrorMessage", _localizer["Failed to send OTP Please try again later"]);
                            return View(model);
                        }
                        var token = TokenHandler.GenerateToken(user.Id);
                        HttpContext.Session.SetString("OTPSessionToken", token);
                        return RedirectToAction("VerifyOTP", new { language });
                    }
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        if (!string.IsNullOrWhiteSpace(returnUrl))
                        {
                            var localizedUrl = $"/{userLanguage}" + returnUrl.Substring(returnUrl.IndexOf('/', 1));
                            return LocalRedirect(localizedUrl);
                        }
                        return RedirectToAction("Index", "Home", new { language = userLanguage });
                    }

                    else
                    {
                        ModelState.AddModelError("ErrorMessage", _localizer["Invalid login attempt."]);

                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("ErrorMessage", _localizer["User Not Exist"]);

                    return View(model);
                }

            }
            return View(model);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOTP(string? language = "en")
        {
            ViewData["Title"] = _localizer["Verify OTP"];

            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = _localizer["Invalid or expired token."].Value;
                return RedirectToAction("Login", new { language });
            }
            var model = new VerifyOTPViewModel
            {
                Language = language
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOTP(VerifyOTPViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Invalid or expired token."]);
                return View(model);
            }

            var isValid = await _otpService.VerifyOTPAsync(userId, model.OTP, OTPFor.Login);
            if (isValid)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    // await _signInManager.SignInAsync(user, isPersistent: false);
                    HttpContext.Session.SetString("AuthToken", TokenHandler.GenerateToken(userId));
                    HttpContext.Session.Remove("OTPSessionToken");
                    return RedirectToAction("ResetPassword");
                }
            }
            ModelState.AddModelError("ErrorMessage", _localizer["Invalid or expired OTP."]);
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ResendOTP(string? language = "en")
        {
            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", new { language });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", new { language });
            }

            // Check if user can resend OTP
            var (canResend, errorMessage, minutesLeft) = await _otpService.CanResendOTPAsync(userId, OTPFor.Login);
            if (!canResend)
            {
                TempData["ErrorMessage"] = _localizer[errorMessage].Value;
                return RedirectToAction("VerifyOTP", new { language });
            }

            var latestOTP = await _otpService.GetLatestOTPAsync(userId, OTPFor.Login);
            if (latestOTP != null)
            {
                latestOTP.ResendCount++;
                await _otpService.UpdateAsync(latestOTP);
            }

            var success = await _otpService.GenerateAndSendOTPAsync(user, OTPFor.Login);
            if (!success)
            {
                TempData["ErrorMessage"] = _localizer["Failed to send OTP. Please try again later."].Value;
                return RedirectToAction("VerifyOTP", new { language });
            }

            // Update session with new token
            var newToken = TokenHandler.GenerateToken(userId);
            HttpContext.Session.SetString("OTPSessionToken", newToken);

            TempData["SuccessMessage"] = _localizer["A new OTP has been sent to your email."].Value;
            return RedirectToAction("VerifyOTP", new { language });
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            ViewData["Title"] = _localizer["Reset Password"];
            return View(new ResetPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var token = HttpContext.Session.GetString("AuthToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                ModelState.AddModelError("ErrorMessage", _localizer["User not found."]);
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Passwords do not match."]);
                return View(model);
            }

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
            user.FirstTimeLogin = false;
            user.IsMigrated = false;
            await _userManager.UpdateAsync(user);

            await _signInManager.SignInAsync(user, isPersistent: false);
            HttpContext.Session.Remove("AuthToken");

            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region Register
       
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string? returnUrl = null, string? language = "en")
        {
            ViewData["Title"] = _localizer["Register"];

            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            var enableVerification = await _configuration.GetEnableVerificationAsync();

            RegisterViewModel model = new RegisterViewModel
            {
                ReturnUrl = returnUrl,
                EnableVerification = enableVerification,
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null, string? language = "en")
        {
            ViewData["Title"] = _localizer["Register"];

            model.ReturnUrl = returnUrl;
            if (ModelState.IsValid)
            {
                var result = await _userService.AddWebUserAsync(model).ConfigureAwait(false);
                if (result.Succeeded)
                {
                    var userInfo = await _userManager.FindByIdAsync(result.UserId);
                    if (userInfo != null)
                    {
                        // If verification is enabled, redirect to select verification method
                        if (model.EnableVerification)
                        {
                            var token = TokenHandler.GenerateToken(userInfo.Id);
                            HttpContext.Session.SetString("OTPSessionToken", token);
                            HttpContext.Session.SetString("RegisterModel", System.Text.Json.JsonSerializer.Serialize(model));
                            return RedirectToAction("SelectVerificationMethod", new { language });
                        }

                        // If no verification, sign in directly
                        await _signInManager.SignInAsync(userInfo, isPersistent: false);
                        if (!string.IsNullOrWhiteSpace(returnUrl))
                        {
                            return LocalRedirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Home", new { language });
                    }
                }
                AddErrors(result, "ErrorMessage");
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult SelectVerificationMethod(string? language = "en")
        {
            ViewData["Title"] = _localizer["Select Verification Method"];

            var token = HttpContext.Session.GetString("OTPSessionToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = _localizer["Invalid or expired session."].Value;
                return RedirectToAction("Register", new { language });
            }

            var model = new SelectVerificationMethodViewModel
            {
                Language = language
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SelectVerificationMethod(SelectVerificationMethodViewModel model, string? language = "en")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Invalid or expired token."]);
                return View(model);
            }

            var registerModelJson = HttpContext.Session.GetString("RegisterModel");
            if (string.IsNullOrEmpty(registerModelJson))
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Session data is missing."]);
                return View(model);
            }

            var registerModel = System.Text.Json.JsonSerializer.Deserialize<RegisterViewModel>(registerModelJson);
            if (registerModel == null)
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Invalid session data."]);
                return View(model);
            }

            var code = await _otpService.GenerateOTPAsync(userId, OTPFor.Register);
            if (code is not null)
            {
                HttpContext.Session.SetString("VerificationMethod", model.VerificationMethod.ToString());

                if (model.VerificationMethod == VerificationMethod.Mobile)
                {
                    if (!string.IsNullOrWhiteSpace(registerModel.MobileNumber))
                    {
                        await _smsService.SendOTPViaSMSAsync(registerModel.MobileNumber, code);
                        return RedirectToAction("VerifyRegisterOTP", new { language });
                    }
                }
                else if (model.VerificationMethod == VerificationMethod.Email)
                {
                    if (!string.IsNullOrWhiteSpace(registerModel.Email))
                    {
                        await _emailService.SendOTPEmail(registerModel.Email, code,language);
                        return RedirectToAction("VerifyRegisterOTP", new { language });
                    }
                }
                ModelState.AddModelError("ErrorMessage", _localizer["Verification method is not available."]);
            }
            else
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Failed to generate OTP."]);
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyRegisterOTP(string? language = "en")
        {
            ViewData["Title"] = _localizer["Verify OTP"];

            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = _localizer["Invalid or expired token."].Value;
                return RedirectToAction("Register", new { language });
            }

            var verificationMethodStr = HttpContext.Session.GetString("VerificationMethod");
            var verificationMethod = Enum.TryParse<VerificationMethod>(verificationMethodStr, out var method)
                ? method
                : VerificationMethod.Email;

            var model = new VerifyOTPViewModel
            {
                Language = language,
                VerificationMethod = verificationMethod
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyRegisterOTP(VerifyOTPViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Invalid or expired token."]);
                return View(model);
            }

            var (canAttempt, attemptErrorMessage, _) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
            if (!canAttempt)
            {
                ModelState.AddModelError("ErrorMessage", _localizer[attemptErrorMessage]);
                return View(model);
            }

            var isValid = await _otpService.VerifyRegisterOTPAsync(userId, model.OTP, OTPFor.Register);
            if (isValid)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var verificationMethodStr = HttpContext.Session.GetString("VerificationMethod");
                    var verificationMethod = Enum.TryParse<VerificationMethod>(verificationMethodStr, out var method)
                        ? method
                        : VerificationMethod.Email;

                    if (verificationMethod == VerificationMethod.Mobile)
                    {
                        if (user.UserInfo != null)
                            user.UserInfo.ConfirmedMobile = true;

                        await _userManager.UpdateAsync(user);
                        await _guestUserService.LinkGuestDataToUserAsync(userId, user.UserInfo?.Mobile, VerificationMethod.Mobile);
                    }
                    else if (verificationMethod == VerificationMethod.Email)
                    {
                        user.EmailConfirmed = true;
                        await _userManager.UpdateAsync(user);
                        await _guestUserService.LinkGuestDataToUserAsync(userId, user.Email, VerificationMethod.Email);
                    }

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    HttpContext.Session.Remove("OTPSessionToken");
                    HttpContext.Session.Remove("VerificationMethod");
                    HttpContext.Session.Remove("RegisterModel");
                    return RedirectToAction("Index", "Home", new { model.Language });
                }
            }

            var (canAttemptAfter, errorMessage, _) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
            if (!canAttemptAfter)
            {
                ModelState.AddModelError("ErrorMessage", _localizer[errorMessage]);
            }
            else
            {
                ModelState.AddModelError("ErrorMessage", _localizer["Invalid OTP code."]);
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ResendRegisterOTP(string? language = "en")
        {
            var token = HttpContext.Session.GetString("OTPSessionToken");
            var userId = TokenHandler.DecryptToken(token);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Register", new { language });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return RedirectToAction("Register", new { language });

            var (canAttempt, errorMessage, _) = await _otpService.CanAttemptOTPAsync(userId, OTPFor.Register);
            if (!canAttempt)
            {
                TempData["ErrorMessage"] = _localizer[errorMessage].Value;
                return RedirectToAction("VerifyRegisterOTP", new { language });
            }

            var verificationMethodStr = HttpContext.Session.GetString("VerificationMethod");
            var verificationMethod = Enum.TryParse<VerificationMethod>(verificationMethodStr, out var method)
                ? method
                : VerificationMethod.Email;

            var code = await _otpService.GenerateOTPAsync(userId, OTPFor.Register);
            if (code != null)
            {
                bool success = false;
                if (verificationMethod == VerificationMethod.Mobile && !string.IsNullOrWhiteSpace(user.UserInfo?.Mobile))
                {
                    await _smsService.SendOTPViaSMSAsync(user.UserInfo.Mobile, code);
                    success = true;
                }
                else if (verificationMethod == VerificationMethod.Email && !string.IsNullOrWhiteSpace(user.Email))
                {
                    await _emailService.SendOTPEmail(user.Email, code);
                    success = true;
                }

                if (success)
                {
                    var newToken = TokenHandler.GenerateToken(userId);
                    HttpContext.Session.SetString("OTPSessionToken", newToken);

                    var successMessage = verificationMethod == VerificationMethod.Mobile
                        ? _localizer["A new OTP has been sent to your mobile."].Value
                        : _localizer["A new OTP has been sent to your email."].Value;

                    TempData["SuccessMessage"] = successMessage;
                    return RedirectToAction("VerifyRegisterOTP", new { language });
                }
            }

            TempData["ErrorMessage"] = _localizer["Failed to send OTP. Please try again later."].Value;
            return RedirectToAction("VerifyRegisterOTP", new { language });
        }

        #endregion

        #region Forget Password
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordApi model, string language)
        {
            var result = await _userService.ForgetPassword(model);

            TempData["SuccessMessage"] = language == "en"
                ? "Your password has been sent to your email."
                : "لقد تم إرسال كلمة المرور الخاصة بك إلى البريد الإلكتروني الخاص بك";

            return View();
        }
        #endregion

        #region External Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Request a redirect to the external login provider.
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            return Challenge(properties, provider);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {

            if (remoteError != null)
            {
                ViewData["ErrorMessage"] = $"Error from external provider: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            var email = info?.Principal.FindFirstValue(ClaimTypes.Email);

            if (info == null)
            {
                return RedirectToAction(nameof(Login));

            }
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index), "Home");
            }
            if (result.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout));
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["LoginProvider"] = info.LoginProvider;
                var nameIdentifier = info.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
                var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName);
                var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname);
                var provider = info.LoginProvider switch
                {
                    "Facebook" => Provider.Facebook,
                    "Google" => Provider.Google,
                    "Apple" => Provider.Apple,
                    _ => Provider.Web
                };
                return View("ExternalLogin", new ExternalLoginViewModel
                {
                    Email = email,
                    IdToken = nameIdentifier,
                    FullName = $"{firstName} {lastName}",
                    Provider = provider,
                });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginViewModel model, string language, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await _signInManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    throw new ApplicationException("Error loading external login information during confirmation.");
                }

                var password = Guid.NewGuid().ToString();
                var register = new RegisterViewModel()
                {
                    Email = model.Email,
                    MobileNumber = model.MobileNumber,
                    FullName = model.FullName,
                    Provider = model.Provider,
                    IdToken = model.IdToken,
                    GoogleAccessToken = model.GoogleAccessToken,
                    Password = model.Password ?? password,
                    ConfirmPassword = model.ConfirmPassword ?? password,
                };
                var result = await _userService.AddWebUserAsync(register).ConfigureAwait(false);

                if (result.Succeeded)
                {
                    var userInfo = await _userManager.FindByIdAsync(result.UserId);
                    var addLoginByProvider = await _userManager.AddLoginAsync(userInfo, info);
                    if (addLoginByProvider.Succeeded)
                    {
                        if (userInfo != null)
                        {
                            // if Enable Verify True
                            if (model.EnableVerification)
                            {
                                var token = TokenHandler.GenerateToken(userInfo.Id);
                                HttpContext.Session.SetString("OTPSessionToken", token);
                                HttpContext.Session.SetString("RegisterModel", System.Text.Json.JsonSerializer.Serialize(register));
                                return RedirectToAction("SelectVerificationMethod", new { language });
                            }
                        }

                        await _signInManager.SignInAsync(userInfo, isPersistent: false);
                        return RedirectToAction("Index", "Profile", new { language });
                    }

                }
                AddErrors(result);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(nameof(ExternalLogin), model);
        }

        #endregion
       
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout()
        {
            return View();
        }

        private void AddErrors(IdentityResultViewModel result, string? key = null)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError((key ?? error.Code) ?? string.Empty, _localizer[error.Description].Value);
            }
        }
        public async Task<IActionResult> Logout(string? language)
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            return RedirectToAction("Index", "Home", new { language });

        }
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Login");
            }
        }


    }
}