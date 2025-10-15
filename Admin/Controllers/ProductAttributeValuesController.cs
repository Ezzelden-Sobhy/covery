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
    public class ProductAttributeValuesController : LoggedControllerBase
    {
        private readonly IProductAttributeValueService  _productAttributeValueService;
        private readonly IProductAttributeMappingService  _productAttributeMappingService;


        public ProductAttributeValuesController(IProductAttributeValueService productAttributeValueService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IProductAttributeMappingService productAttributeMappingService)
            : base(productAttributeValueService, mediator, httpContext, userManager)
        {
            _productAttributeValueService = productAttributeValueService;
            _productAttributeMappingService = productAttributeMappingService;
        }


        public async Task<ActionResult> Index(int productAttributeMappingId)
        {
            var result = await _productAttributeValueService.GetAllAsync(productAttributeMappingId);
            ViewBag.attributeType = await _productAttributeMappingService.GetAttributeTypeAsync(productAttributeMappingId);

            ViewBag.productAttributeMappingId = productAttributeMappingId;
            return View(result);
        }


        public async Task<IActionResult> Create(int productAttributeMappingId  )
        {

            ViewBag.productAttributeMappingId = productAttributeMappingId;
            ViewBag.attributeType = await _productAttributeMappingService.GetAttributeTypeAsync(productAttributeMappingId);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int productAttributeMappingId , ProductAttributeValueVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _productAttributeValueService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index) , new { productAttributeMappingId = productAttributeMappingId });
                    }
                }
                catch
                {
                }

            }

            ViewBag.productAttributeMappingId = productAttributeMappingId;

            return View(model);
        }

        public async Task<ActionResult> Edit(int productAttributeMappingId , int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _productAttributeValueService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.productAttributeMappingId = productAttributeMappingId;
            ViewBag.attributeType = await _productAttributeMappingService.GetAttributeTypeAsync(productAttributeMappingId);

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int productAttributeMappingId , int id, ProductAttributeValueVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _productAttributeValueService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { productAttributeMappingId = productAttributeMappingId  });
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
            ViewBag.productAttributeMappingId = productAttributeMappingId;
            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(int productAttributeMappingId , int id)
        {
            if (id == null || id == 0)
            {
                return Json("Failed");

            }
            var result = await _productAttributeValueService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _productAttributeValueService.AnyAsync(id);
        }
    }
}
