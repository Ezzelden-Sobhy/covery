using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using Data.Service;
using DocumentFormat.OpenXml.Office2010.Excel;
using Domain.Models;
using Domain.Models.ManageUser;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.Product;
using Domain.Models.Sections;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class SectionProductsController : LoggedControllerBase
    {
        private readonly ISectionProductService       _sectionProductService;
        private readonly ICategoryService        _categoryService;
        private readonly IBrandService         _brandService;

        public SectionProductsController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ISectionProductService sectionProductService, ICategoryService categoryService, IBrandService brandService)
            : base(sectionProductService, mediator, httpContext, userManager)
        {
            _sectionProductService = sectionProductService;
            _categoryService = categoryService;
            _brandService = brandService;
        }


        public async Task<ActionResult> Index(int id)
        {
            ViewData["id"] = id;
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Brands = await _brandService.GetAllAsync();
            var model = new ProductViewModel();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UnAssignedProductsLoadTable([FromBody] JqueryDataTablesParameters param, int id, int? category = null , int? brand = null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _sectionProductService.UnAssignedProductsLoadTable(param, id, category , brand);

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
                return new JsonResult(new { error = "Internal Server Error" });
            }

        }
        [HttpPost]
        public async Task<IActionResult> AssignedProductsLoadTable([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _sectionProductService.AssignedProductsLoadTable(param, id);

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
                return new JsonResult(new { error = "Internal Server Error" });
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddProducts(int id, List<int> unassigned)
        {
            try
            {

                var result = await _sectionProductService.AddProductsToSectionAsync(id, unassigned);
                if (result)
                {

                    return Json(new { status = "success" });
                }
            }
            catch
            {
            }

            return Json(new { status = "failed" });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RemoveProducts(int id, List<int> assigned)
        {
            try
            {

                var result = await _sectionProductService.RemoveProductsFromSectionAsync(id, assigned);
                if (result)
                {

                    return Json(new { status = "success" });
                }
            }
            catch
            {
            }

            return Json(new { status = "failed" });
        }






        #region Edit
        public async Task<ActionResult> Get(int id)
        {
            if (id <= 0)
                return NotFound();

            var match = await _sectionProductService.Get(id);

            return PartialView("_RelatedProduct", match);
        }

        public async Task<JsonResult> JsonEdit(SectionProductVM model)
        {
            var result = await _sectionProductService.Update(model);
            if (result)
            {
                return Json("Saved");

            }
            return Json("Failed");
        }


        #endregion




    }
}
