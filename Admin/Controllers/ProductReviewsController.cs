using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using Domain.Models;
using Domain.Models.ManageUser;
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
    public class ProductReviewsController : LoggedControllerBase
    {
        private readonly IProductReviewService  _productReviewService;

        public ProductReviewsController(IProductReviewService  productReviewService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext )
            : base(productReviewService, mediator, httpContext, userManager)
                {
            _productReviewService = productReviewService;
                }


        public IActionResult Index()
        {
            return View(new ProductReviewDataTable());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _productReviewService.GetDataTableAsync(param);


                return new JsonResult(new JqueryDataTablesResult<ProductReviewDataTable>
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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> ApproveSelectedByIds([FromForm] List<int>? unassigned)
        {
            if (unassigned == null || unassigned.Count == 0)
            {
                return Json("Failed");

            }
            var result = await _productReviewService.ApproveSelectedByIdsAsync(unassigned);
            return Json(result ? "Approved" : "Failed");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> DeleteSelectedByIds([FromForm] List<int>? unassigned)
        {
            if (unassigned == null || unassigned.Count == 0)
            {
                return Json("Failed");

            }
            var result = await _productReviewService.DeleteSelectedByIdsAsync(unassigned);
            return Json(result ? "Approved" : "Failed");
        }







        #region Other 
        public async Task<ActionResult> Edit( int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _productReviewService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int Id, ProductReviewVM model)
        {
            if (Id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _productReviewService.UpdateAsync(model);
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
            return View(model);
        }
        public async Task<JsonResult> JsonDelete(  int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _productReviewService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }
        public async Task<bool> IsExist(int id)
        {
            return await _productReviewService.AnyAsync(id);
        }
        #endregion
    }
}
