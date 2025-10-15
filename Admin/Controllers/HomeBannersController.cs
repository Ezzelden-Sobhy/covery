using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class HomeBannersController : LoggedControllerBase
    {
        private readonly IHomeBannerService      _homeBannerService;

        public HomeBannersController(  IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IHomeBannerService  homeBannerService)
            : base(homeBannerService, mediator, httpContext, userManager)
        {
            _homeBannerService = homeBannerService;
        }


        public async Task<ActionResult> Index()
        {
            var result = await _homeBannerService.GetAllAsync();
            return View(result);
        }


        public async Task<IActionResult> Create( )
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create( BannerVM  model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _homeBannerService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            return View(model);
        }

        public async Task<ActionResult> Edit(int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _homeBannerService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int id, BannerVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _homeBannerService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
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

            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(   int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _homeBannerService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _homeBannerService.AnyAsync(id);
        }
    }
}
