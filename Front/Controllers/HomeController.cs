using System.Diagnostics;
using System.Security.Claims;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Application.ViewModels;
using Application.ViewModels.Users;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly IHomePageService   _homePageService;
    private readonly ISubscriberService    _subscriberService;
    private readonly ICacheService _cache;
    private readonly ISectionService     _sectionService;
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HomeController(IConfiguration configuration, IHomePageService homePageService, ISubscriberService subscriberService, ISectionService sectionService, IHttpContextAccessor httpContextAccessor, IUserService userService)
    {
        _configuration = configuration;
        _homePageService = homePageService;
        _subscriberService = subscriberService;
        _sectionService = sectionService;
        _httpContextAccessor = httpContextAccessor;
        _userService = userService;
    }


    public async Task<IActionResult> Index(string language)
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _homePageService.GetHomePageAsync(language, userId);
        return View(result);
    }

    public IActionResult ClearMemoryCache()
    {
        _cache.ClearMemoryCache();
        return RedirectToAction("Index");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> Subscribe(string language, SubscriberVM model)
    {
        if (!ModelState.IsValid)
        {
            return Json("Invalid data");
        }

        var exist = await _subscriberService.AnyAsync(model.Email);
        if (exist)
            return Json("Exist");

        var result = await _subscriberService.AddAsync(model);
        if (result)
        {
            return Json("Success");
        }
        return Json("Failed");
    }
   
    public async Task<IActionResult> UpdateLanguage(string language)
    {
        var type = Extantion.GetLanguageTypeByCode(language);
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId != null)
        {
            await _userService.UpdateUserSettings(userId, new UserSettingsVm(){Language = type});

        }
        var currentUrl = Request.Headers["Referer"].ToString();
        var localizedUrl = Extantion.ChangeLanguageInUrl(currentUrl, language);
            
        return Redirect(localizedUrl);
    }
    
    [HttpPost]
    public async Task<IActionResult> IncrementClickCount([FromQuery] int id)
    {
        bool isIncremented = await _sectionService.IncrementClickCount(id);
        return Ok();
    }

    public async Task<IActionResult> Redirect()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        string? language = null;
        if (userId != null)
        {
            var result = await _userService.GetUserSettings(userId);
            if (result != null) language = Extantion.GetLanguageByType(result.Language);
        }

        return RedirectToAction("Index", new { language =language ?? _configuration["DefaultLanguage"] });
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}