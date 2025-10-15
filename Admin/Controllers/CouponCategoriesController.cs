using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Domain.Models;
using Domain.Models.Coupon;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class CouponCategoriesController : LoggedControllerBase
    {
        private readonly ICouponCategoryService     _couponCategoryService;
        private readonly ICategoryService  _categoryService;


        public CouponCategoriesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICouponCategoryService  couponCategoryService, ICategoryService  categoryService)
            : base(couponCategoryService, mediator, httpContext, userManager)
        {
            _couponCategoryService = couponCategoryService;
            _categoryService = categoryService;
        }


        public async Task<ActionResult> Index(int id)
        {


            ViewData["id"] = id;
            ViewBag.Categories = await _categoryService.GetMultiSCategoriesForSection(id);
            var model = new CouponCodeWithCategory { CouponCodeId = id };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(CouponCodeWithCategory model)
        {


            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _couponCategoryService.AddCategoriesAsync(model.CouponCodeId, model.Categories);
                    if (result)
                    {

                        return RedirectToAction(nameof(Index), new { id = model.CouponCodeId });
                    }
                }
                catch
                {
                }

            }
            ViewBag.MultiCategories = await _categoryService.GetMultiSCategoriesForSection(model.CouponCodeId, model.Categories);
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _couponCategoryService.GetAllDataTable(param, id);

                return new JsonResult(new JqueryDataTablesResult<CouponCategoryVM>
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


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == null || id == 0)
            {
                return Json("Failed");

            }
            var result = await _couponCategoryService.DeleteAsync((int)id);
            if (result)
            {
               
               return Json("Removed");
            }
            return Json("Failed");
        }


    }
}
