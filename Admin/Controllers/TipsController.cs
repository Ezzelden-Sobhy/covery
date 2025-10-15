using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using Domain.Models;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class TipsController : LoggedControllerBase
    {
        private readonly ITipService      _tipService;

        public TipsController(  IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ITipService  tipService)
            : base(tipService, mediator, httpContext, userManager)
        {
            _tipService = tipService;
        }


        public async Task<ActionResult> Index()
        {
            var result = await _tipService.GetAllAsync();
            return View(result);
        }


        public async Task<IActionResult> Create( )
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create( TipVM  model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _tipService.AddAsync(model);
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
            var result = await _tipService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int id, TipVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _tipService.UpdateAsync(model);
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


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == null || id == 0)
            {
                return Json("Failed");

            }
            var result = await _tipService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _tipService.AnyAsync(id);
        }
    }
}
