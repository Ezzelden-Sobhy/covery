using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;

namespace Embassy_Booking.Admin.Controllers
{
    [Authorize(Roles = "Admin, Editor")]
    public class HomeController : Controller
    {
        public ICategoryService _categoryService;
        public IProductService _productService;
        public IOdooService _odooService;

        public HomeController(ICategoryService categoryService, IOdooService odooService,
            IProductService productService)
        {
            _categoryService = categoryService;
            _odooService = odooService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Filter(int? cid, int? sid)
        {
            if (cid is > 0)
            {
                var getCategories = await _categoryService.GetSubcategories((int)cid);
                var categoryIds = new HashSet<int>();
                var productIds = new List<int>();
                if (getCategories is { Count : > 0 })
                {
                    categoryIds = _categoryService.GetDistinctIds(getCategories);
                    categoryIds.Add((int)cid);
                    productIds = await _productService.GetProductIdsByCategoryIds(categoryIds);
                }
                else
                {
                    categoryIds.Add((int)cid);
                    productIds = await _productService.GetProductIdsByCategoryIds(categoryIds);
                }

                List<ProductAttributeFilterMappingDto>? getAttributesAndValues = null;
                if (productIds != null)
                {
                     getAttributesAndValues = await _productService.GetProductAttributesFilterAsync(productIds);
                }
                
                return Json(new {getAttributesAndValues });
            }

            if (sid is > 0)
            {
                var productIds = await _productService.GetProductIdsBySectionId(sid.Value);
                List<ProductAttributeFilterMappingDto>? getAttributesAndValues = null;
                if (productIds != null)
                {
                    getAttributesAndValues = await _productService.GetProductAttributesFilterAsync(productIds);
                }

                return Json(new { getAttributesAndValues });
            }
            return Json("ok");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}