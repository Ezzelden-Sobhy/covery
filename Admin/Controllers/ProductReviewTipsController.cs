using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Product;
using Domain.Models;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class ProductReviewTipsController : LoggedControllerBase
    {
        private readonly IProductReviewTipService  _reviewTipService;

        public ProductReviewTipsController(IProductReviewTipService  reviewTipService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext )
            : base(reviewTipService, mediator, httpContext, userManager)
                {
            _reviewTipService = reviewTipService;
                }


        public async Task<ActionResult> Index(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            var result = await _reviewTipService.GetAllAsync(ProductId);
            return View(result);
        }


        public async Task<IActionResult> Create(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int ProductId, ProductReviewTipVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _reviewTipService.AddAsync(model);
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
            return View(model);
        }

        public async Task<ActionResult> Edit(int ProductId,int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _reviewTipService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.ProductId = ProductId;
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int ProductId, int id, ProductReviewTipVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _reviewTipService.UpdateAsync(model);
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
            return View(model);
        }

       
        public async Task<JsonResult> JsonDelete(   int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _reviewTipService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _reviewTipService.AnyAsync(id);
        }
    }
}
