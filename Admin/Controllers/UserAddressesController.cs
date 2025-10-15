using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Users;
using Domain.Models;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class UserAddressesController : LoggedControllerBase
    {
        private readonly IUserAddressService      _userAddressService;
        private readonly ICityService       _cityService;
        private readonly IStateService      _stateService;

        public UserAddressesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IUserAddressService userAddressService, ICityService cityService, IStateService stateService)
            : base(userAddressService, mediator, httpContext, userManager)
        {
            _userAddressService = userAddressService;
            _cityService = cityService;
            _stateService = stateService;
        }


        public async Task<ActionResult> Index(string UserId)
        {
            ViewBag.UserId = UserId;
            var result = await _userAddressService.GetAllAsync(UserId);
            return View(result);
        }


        public async Task<IActionResult> Create(string UserId)
        {
            ViewBag.UserId = UserId;

            ViewBag.states = await _stateService.GetSelectListAsync("en");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(string UserId, UserAddressVM  model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _userAddressService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { UserId = UserId });
                    }
                }
                catch
                {
                }

            }

            ViewBag.cities = await _cityService.GetCitySelectListAsync(model.CityId);
            ViewBag.states = await _stateService.GetSelectListAsync("en", model.StateId);

            ViewBag.UserId = UserId;

            return View(model);
        }

        public async Task<ActionResult> Edit(string UserId, int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _userAddressService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.cities = await _cityService.GetCitySelectListAsync(Id);
            ViewBag.states = await _stateService.GetSelectListAsync("en", Id);
            ViewBag.UserId = UserId;
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(string UserId, int id, UserAddressVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _userAddressService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { UserId = UserId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsExist(model.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewBag.cities = await _cityService.GetCitySelectListAsync(model.CityId);
            ViewBag.states = await _stateService.GetSelectListAsync("en", model.StateId);
            ViewBag.UserId = UserId;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetCities(int stateId )
        {

            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(stateId, language:"en");
            return PartialView("_Cities");
        }
       
        [HttpGet]
        public async Task<IActionResult> GetCitiesByStatId(int stateId, int? cityId  = null)
        {
            
            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(stateId , cityId , "en");
            return PartialView("_Cities");
        }
       
        public async Task<JsonResult> JsonDelete(string UserId, int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _userAddressService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _userAddressService.AnyAsync(id);
        }
    }
}
