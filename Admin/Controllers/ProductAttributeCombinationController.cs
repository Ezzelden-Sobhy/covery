using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class ProductAttributeCombinationController : LoggedControllerBase
    {
        private readonly IProductAttributeCombinationService  _productAttributeCombinationService;
        private readonly IProductAttributeMappingService _productAttributeMappingService;

        public ProductAttributeCombinationController(IMediator mediator, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext, ITipService tipService, IProductAttributeCombinationService productAttributeCombinationService, IProductAttributeMappingService productAttributeMappingService) : base(tipService, mediator, httpContext, userManager)
        {
            _productAttributeCombinationService = productAttributeCombinationService;
            _productAttributeMappingService = productAttributeMappingService;
        }

        public async Task<IActionResult> Index(int productId)
        {
            ViewBag.productId = productId;
            var combinations = await _productAttributeCombinationService.GetAllAsync(productId);
            return View(combinations);
        }



        public async Task<IActionResult> Create(int productId)
        {
            ViewBag.productId = productId;

            var model = new ProductAttributeCombinationViewModel
            {
                ProductId = productId,
                ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(productId)
            };

            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> GenerateAllCombinations(int productId)
        {
            var createdCount = await _productAttributeCombinationService.GenerateAllCombinationsAsync(productId);

            TempData["Success"] = $"{createdCount} new combinations were created.";

            return RedirectToAction("Index", new { productId });
        }




        [HttpPost]
        public async Task<IActionResult> Create(ProductAttributeCombinationViewModel model)
        {
            if (model.SelectedAttributeValueIds == null || !model.SelectedAttributeValueIds.Any())
            {
                ModelState.AddModelError("", "You need to choose at least one attribute.");
                model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);
                return View(model);
            }

            if (ModelState.IsValid)
            {

                if (await _productAttributeCombinationService.CombinationExistsAsync(model.ProductId, model.SelectedAttributeValueIds, model.Id))
                {
                    ModelState.AddModelError("", "A combination with the selected attribute values already exists.");
                    model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);
                    return View(model);
                }

                var result = await _productAttributeCombinationService.AddAsync(model);
                if (result)
                {
                    return RedirectToAction("Index", new { productId = model.ProductId });
                }
            }

            model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int productId, int id)
        {
            var model = await _productAttributeCombinationService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }
            ViewBag.productId = productId;
            model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(ProductAttributeCombinationViewModel model)
        {

            if (ModelState.IsValid)
            {
                if (await _productAttributeCombinationService.CombinationExistsAsync(model.ProductId, model.SelectedAttributeValueIds, model.Id))
                {
                    ModelState.AddModelError("", "A combination with the selected attribute values already exists.");
                    model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);
                    return View(model);
                }

                var result = await _productAttributeCombinationService.UpdateAsync(model);

                if (result)
                {
                    return RedirectToAction("Index", new { productId = model.ProductId });
                }
            }

            model.ProductAttributeMappings = await _productAttributeMappingService.GetByProductIdAsync(model.ProductId);
            return View(model);
        }


        public async Task<JsonResult> JsonDelete(int productId,int id)
        {
            if (id == null || id == 0)
                return Json("Failed");


            var result = await _productAttributeCombinationService.DeleteAsync((int)id);
            if (result)
                return Json("Removed");

            return Json("Failed");
        }










    }
}
