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
    public class SectionCategoriesController : LoggedControllerBase
    {
        private readonly ISectionCategoryService    _sectionCategoryService;
        private readonly ICategoryService  _categoryService;


        public SectionCategoriesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ISectionCategoryService sectionCategoryService, ICategoryService  categoryService)
            : base(sectionCategoryService, mediator, httpContext, userManager)
        {
            _sectionCategoryService = sectionCategoryService;
            _categoryService = categoryService;
        }


        public async Task<ActionResult> Index(int id)
        {


            ViewData["id"] = id;
            ViewBag.Categories = await _categoryService.GetMultiSCategoriesForSection(id);
            var model = new SectionCategory { SectionId = id };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(SectionCategory model)
        {


            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _sectionCategoryService.AddCategoriesToSection(model.SectionId, model.Categories);
                    if (result)
                    {

                        return RedirectToAction(nameof(Index), new { id = model.SectionId });
                    }
                }
                catch
                {
                }

            }
            ViewBag.MultiCategories = await _categoryService.GetMultiSCategoriesForSection(model.SectionId , model.Categories);
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _sectionCategoryService.GetAllDataTable(param, id);

                return new JsonResult(new JqueryDataTablesResult<SectionCategoryVM>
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

        public async Task<ActionResult> Get(int id)
        {
            if (id <= 0)
                return NotFound();

            var model = await _sectionCategoryService.Get(id);

            return PartialView("_SectionCategories", model);
        }

        public async Task<JsonResult> JsonEdit(SectionCategoryVM model)
        {
            var result = await _sectionCategoryService.Update(model);
            if (result)
            {
                return Json("Saved");

            }
            return Json("Failed");
        }


        public async Task<JsonResult> JsonDelete(   int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _sectionCategoryService.Delete((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }


    }
}
