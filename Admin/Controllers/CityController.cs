using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.City;
using AutoMapper;
using Domain.Models;

using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]

    public class CityController : LoggedControllerBase
    {
        private readonly ICityService _cityService;
        private readonly IStateService  _stateService;
        private readonly IMapper _mapper;



        public CityController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMapper mapper, ICityService CityService, IStateService stateService)
            : base(CityService, mediator, httpContext, userManager)
        {
            _mapper = mapper;
            _cityService = CityService;
            _stateService = stateService;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _cityService.GetAllAsync());

        }
        // GET: CityController/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.state = await _stateService.GetSelectListAsync("en");

            return View();
        }

        // POST: CityController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CityVM citiy)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _cityService.AddAsync(citiy);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }
            }
            ViewBag.state = await _stateService.GetSelectListAsync("en", citiy.StateId);
            return View(citiy);
        }

        // GET: CityController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var result = await _cityService.GetAsync(id);
            if (result == null)
            {
                return NotFound();

            }
            ViewBag.state = await _stateService.GetSelectListAsync("en", result.StateId);

            return View(result);
        }

        // POST: CityController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CityVM citiy)
        {
            if (id != citiy.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _cityService.UpdateAsync(citiy);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsBannerExist(citiy.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.state = await _stateService.GetSelectListAsync("en", citiy.StateId);

            return View(citiy);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _cityService.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsBannerExist(int id)
        {
            return await _cityService.AnyAsync(id);
        }
    }
}
