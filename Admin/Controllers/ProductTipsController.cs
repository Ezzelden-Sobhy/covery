using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using Domain.Models;
using Domain.Models.ManageUser;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class ProductTipsController : LoggedControllerBase
    {
        private readonly IProductTipService       _productTipService;

        public ProductTipsController(IProductTipService  productTipService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext )
            : base(productTipService, mediator, httpContext, userManager)
                {
            _productTipService = productTipService;
                }


        public async Task<ActionResult> Index(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            var result = await _productTipService.GetAllAsync(ProductId);
            return View(result);
        }


        public async Task<IActionResult> Create(int ProductId)
        {
            ViewBag.ProductId = ProductId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int ProductId, ProductTipVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _productTipService.AddAsync(model);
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
            var result = await _productTipService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            ViewBag.ProductId = ProductId;
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int ProductId, int id, ProductTipVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _productTipService.UpdateAsync(model);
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
            var result = await _productTipService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _productTipService.AnyAsync(id);
        }
    }
}
