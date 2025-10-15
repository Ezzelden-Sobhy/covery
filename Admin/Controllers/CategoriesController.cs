using Admin.Controllers.Base;
using Application.Service.Implementation.Odoo;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Category;
using Domain.Models;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class CategoriesController : LoggedControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IOdooService _odooService;
        private readonly IConfigurationService _configurationService;
        private readonly IProductService _productService;

        public CategoriesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICategoryService categoryService, IOdooService odooService,
            IConfigurationService configurationService, IProductService productService)
            : base(categoryService, mediator, httpContext, userManager)
        {
            _categoryService = categoryService;
            _odooService = odooService;
            _configurationService = configurationService;
            _productService = productService;
        }


        public async Task<ActionResult> Index()
        {
            var result = await _categoryService.GetAllAsync();

            ViewData["EnableSQSBTN"] = await _configurationService.SendDateToOdooManually();

            return View(result);
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.parentCategories = await _categoryService.GetCategorySelectListAsync();
            return View();
        }


        public async Task<IActionResult> UpdateCategoryFilter(int? id = null)
        {
            var categoryIds = new HashSet<int>();
            var productIds = new List<int>();
            if (id is > 0)
            {
                var getCategories = await _categoryService.GetSubcategories((int)id);
             
                if (id is > 0 && getCategories is { Count : > 0 })
                {
                    categoryIds = _categoryService.GetDistinctIds(getCategories);
                    categoryIds.Add((int)id);
                    productIds = await _productService.GetProductIdsByCategoryIds(categoryIds);
                }
                else
                {
                    categoryIds.Add((int)id);
                    productIds = await _productService.GetProductIdsByCategoryIds(categoryIds);
                }
            }
            else if (id is null)
            {
                categoryIds = await _categoryService.GetCategoryIds();
                if (categoryIds != null) productIds = await _productService.GetProductIdsByCategoryIds(categoryIds);
            }
     
            List<ProductAttributeFilterMappingDto>? getAttributesAndValues = null;
            if (productIds != null)
            {
                getAttributesAndValues = await _productService.GetProductAttributesFilterAsync(productIds);
                var filterDate = JsonConvert.SerializeObject(getAttributesAndValues);
                if (id is null)
                {
                    var result = await _configurationService.UpdateConfigSearchForAllCategories(filterDate);
                    if (result)
                    {
                        return Json("Updated");
                    }
                }
                else if (id is > 0)
                {
                    var result = await _categoryService.UpdateCategoryFilterData(filterDate,(int) id);
                    if (result)
                    {
                        return Json("Updated");
                    }
                }
              
            }

            return Json("failed");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CategoryVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _categoryService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }
            }

            ViewBag.ParentCategories = await _categoryService.GetCategorySelectListAsync(model.Id);

            return View(model);
        }

        public async Task<ActionResult> Edit(int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }

            var result = await _categoryService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.ParentCategories = await _categoryService.GetCategorySelectListAsync(Id);
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CategoryVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _categoryService.UpdateAsync(model);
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

            ViewBag.ParentCategories = await _categoryService.GetCategorySelectListAsync(model.Id);
            return View(model);
        }


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == null)
            {
                return Json("Failed");
            }

            var result = await _categoryService.DeleteAsync((int)id);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _categoryService.AnyAsync(id);
        }

        public async Task<IActionResult> SendSQS()
        {
            await _odooService.PushSQSNotification(OperationType.PushCategorySQS);
            return RedirectToAction(nameof(Index));
        }
    }
}