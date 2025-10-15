using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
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
    [RequiredRoles(new string[] { "Admin", "Mediator" })]

    public class StatesController : LoggedControllerBase
    {
        private readonly IStateService _StateService;
        private readonly IMapper _mapper;



        public StatesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMapper mapper, IStateService  stateService)
            : base(stateService, mediator, httpContext, userManager)
        {
            _mapper = mapper;
            _StateService = stateService;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _StateService.GetAllAsync());

        }
        // GET: CityController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CityController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(StateVM citiy)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _StateService.AddAsync(citiy);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(citiy);

        }

        // GET: CityController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var result = await _StateService.GetAsync(id);
            if (result == null)
            {
                return NotFound();

            }
            return View(result);
        }

        // POST: CityController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, StateVM citiy)
        {
            if (id != citiy.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _StateService.UpdateAsync(citiy);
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

            return View(citiy);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _StateService.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsBannerExist(int id)
        {
            return await _StateService.AnyAsync(id);
        }
    }
}
