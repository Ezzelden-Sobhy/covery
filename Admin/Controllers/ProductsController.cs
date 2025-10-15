using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Implementation.Odoo;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using Domain.Models;
using Domain.Models.ManageUser;
using Domain.Models.Product;
using IoC.Services.Filters;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class ProductsController : LoggedControllerBase
    {
        private readonly IProductService      _productService;
        private readonly ITaxCategoryService       _taxCategoryService;
        private readonly IOdooService        _odooService;
        private readonly IBrandService        _brandService;
        private readonly ICategoryService         _categoryService;
        private readonly ITagService          _tagService;
        private readonly IMapper       _mapper;
        private readonly IConfigurationService _configurationService;


        public ProductsController(IProductService productService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ITaxCategoryService taxCategoryService, IBrandService brandService, ICategoryService categoryService, IMapper mapper, ITagService tagService, IConfigurationService configurationService, IOdooService odooService)
            : base(productService, mediator, httpContext, userManager)
        {
            _productService = productService;
            _taxCategoryService = taxCategoryService;
            _brandService = brandService;
            _categoryService = categoryService;
            _mapper = mapper;
            _tagService = tagService;
            _configurationService = configurationService;
            _odooService = odooService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["EnableSQSBTN"] = await _configurationService.SendDateToOdooManually();

            return View(new ProductViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _productService.GetDataTableAsync(param);


                return new JsonResult(new JqueryDataTablesResult<ProductViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }

        public async Task<IActionResult> Excel()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var products = await _productService.GetDataTableAsync(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<ProductViewModel>(products.Items, "Products", "Products");
        }



        public async Task<IActionResult> Create( )
        {
            ViewBag.TaxCategories = await _taxCategoryService.GetTaxCategorySelectListAsync();
            ViewBag.Brands = await _brandService.GetSelectListAsync();
            ViewBag.Categories = await _categoryService.GetCategoryMultiSelectList();
            ViewBag.Tags = await _tagService.GetMultiSelectList();
            return View();
        }

        [HttpPost, ParameterBasedOnFormName("Continue", "continueEditing")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create( ProductVM   model , bool continueEditing = false)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var response = await _productService.AddAsync(model);
                    if (response)
                    {
                        return  RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }
            ViewBag.TaxCategories = await _taxCategoryService.GetTaxCategorySelectListAsync(model.TaxCategoryId);
            ViewBag.Brands = await _brandService.GetSelectListAsync(model.BrandId);
            ViewBag.Categories = await _categoryService.GetCategoryMultiSelectList();
            ViewBag.Tags = await _tagService.GetMultiSelectList();

            return View(model);
        }


        public async Task<ActionResult> Edit(int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _productService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.TaxCategories = await _taxCategoryService.GetTaxCategorySelectListAsync(result.TaxCategoryId);
            ViewBag.Brands = await _brandService.GetSelectListAsync(result.BrandId);
            ViewBag.Categories = await _categoryService.GetCategoryMultiSelectList();
            ViewBag.Tags = await _tagService.GetMultiSelectList();

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int id, ProductVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _productService.UpdateAsync(model);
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
            ViewBag.TaxCategories = await _taxCategoryService.GetTaxCategorySelectListAsync(model.TaxCategoryId);
            ViewBag.Brands = await _brandService.GetSelectListAsync(model.BrandId);
            ViewBag.Categories = await _categoryService.GetCategoryMultiSelectList();
            ViewBag.Tags = await _tagService.GetMultiSelectList();
            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(   int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _productService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _productService.AnyAsync(id);
        }



        public async Task<IActionResult> SendSQS()
        {
            await _odooService.PushSQSNotification(OperationType.PushProductSQS);
            return RedirectToAction(nameof(Index));
        }





    }
}
