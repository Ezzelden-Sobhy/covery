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
    [RequiredRoles(new string[] { "Admin", "Editor" })]

    public class NationalitiesController : LoggedControllerBase
    {
        private readonly INationalityService  _nationalityService;
        private readonly IMapper _mapper;



        public NationalitiesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMapper mapper, INationalityService  nationalityService)
            : base(nationalityService, mediator, httpContext, userManager)
        {
            _mapper = mapper;
            _nationalityService = nationalityService;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _nationalityService.GetAllAsync());

        }
        // GET: CityController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CityController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(NationalityVM citiy)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _nationalityService.AddAsync(citiy);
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

        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var result = await _nationalityService.GetAsync(id);
            if (result == null)
            {
                return NotFound();

            }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, NationalityVM citiy)
        {
            if (id != citiy.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _nationalityService.UpdateAsync(citiy);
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


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == null || id == 0)
                return Json("Failed");

           
            var result = await _nationalityService.DeleteAsync((int)id);
            if (result)
               return Json("Removed");
          
            return Json("Failed");
        }

        public async Task<bool> IsBannerExist(int id)
        {
            return await _nationalityService.AnyAsync(id);
        }
    }
}
