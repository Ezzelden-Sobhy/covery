using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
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
    public class ProductAttributeMappingsController : LoggedControllerBase
    {
        private readonly IProductAttributeMappingService  _productAttributeMappingService;
        private readonly IProductAttributeService    _productAttributeService;

        public ProductAttributeMappingsController(IProductAttributeMappingService productAttributeMappingService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IProductAttributeService productAttributeService)
            : base(productAttributeMappingService, mediator, httpContext, userManager)
        {
            _productAttributeMappingService = productAttributeMappingService;
            _productAttributeService = productAttributeService;
        }


        public async Task<ActionResult> Index(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            var result = await _productAttributeMappingService.GetAllAsync(ProductId);
            return View(result);
        }


        public async Task<IActionResult> Create(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            ViewBag.Attributes = await _productAttributeService.GetSelectListAsync(ProductId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int ProductId, ProductAttributeMappingVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _productAttributeMappingService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { ProductId = ProductId });
                    }
                }
                catch
                {
                }

            }
            ViewBag.ProductId = ProductId;
            ViewBag.Attributes = await _productAttributeService.GetSelectListAsync(ProductId, model.ProductAttributeId);
            return View(model);
        }

        public async Task<ActionResult> Edit(int ProductId,int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _productAttributeMappingService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.ProductId = ProductId;
            ViewBag.Attributes = await _productAttributeService.GetSelectListAsync(ProductId, result.ProductAttributeId);
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int ProductId, int id, ProductAttributeMappingVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _productAttributeMappingService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { ProductId = ProductId });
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
            ViewBag.ProductId = ProductId;
            ViewBag.Attributes = await _productAttributeService.GetSelectListAsync(ProductId, model.ProductAttributeId);
            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == null || id == 0)
            {
                return Json("Failed");

            }
            var result = await _productAttributeMappingService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _productAttributeMappingService.AnyAsync(id);
        }
    }
}
