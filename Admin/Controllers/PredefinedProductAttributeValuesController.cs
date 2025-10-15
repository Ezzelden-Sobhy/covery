using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Category;
using Domain.Models;
using Domain.Models.ManageUser;
using Domain.Models.ProductAttributes;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class PredefinedProductAttributeValuesController : LoggedControllerBase
    {
        private readonly IPredefinedProductAttributeValueService  _predefinedProductAttributeValueService;

        public PredefinedProductAttributeValuesController(IPredefinedProductAttributeValueService  predefinedProductAttributeValueService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext )
            : base(predefinedProductAttributeValueService, mediator, httpContext, userManager)
                {
            _predefinedProductAttributeValueService = predefinedProductAttributeValueService;
                }


        public async Task<ActionResult> Index(int productAttributeId )
        {
            var result = await _predefinedProductAttributeValueService.GetAllAsync(productAttributeId);

            ViewBag.ProductAttributeId = productAttributeId;
            return View(result);
        }


        public async Task<IActionResult> Create(int productAttributeId  )
        {


            ViewBag.ProductAttributeId = productAttributeId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int productAttributeId , PredefinedProductAttributeValueVM  model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _predefinedProductAttributeValueService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index) , new { productAttributeId = productAttributeId });
                    }
                }
                catch
                {
                }

            }

            ViewBag.ProductAttributeId = productAttributeId;

            return View(model);
        }

        public async Task<ActionResult> Edit(int productAttributeId , int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _predefinedProductAttributeValueService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.ProductAttributeId = productAttributeId;

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int productAttributeId , int id, PredefinedProductAttributeValueVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _predefinedProductAttributeValueService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { productAttributeId = productAttributeId  });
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
            ViewBag.ProductAttributeId = productAttributeId;
            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(int productAttributeId , int id)
        {
            if (id == null || id == 0)
            {
                return Json("Failed");

            }
            var result = await _predefinedProductAttributeValueService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _predefinedProductAttributeValueService.AnyAsync(id);
        }
    }
}
