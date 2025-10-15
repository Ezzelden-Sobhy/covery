using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Coupon;
using AutoMapper;
using Domain.Models;
using Domain.Models.Coupon;
using Domain.Models.ManageUser;
using IoC.Services.Filters;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class CouponCodesController : LoggedControllerBase
    {
        private readonly ICouponCodeService      _couponCodeService;
        private readonly IMapper       _mapper;

        public CouponCodesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICouponCodeService couponCodeService, IMapper mapper)
            : base(couponCodeService, mediator, httpContext, userManager)
        {
            _couponCodeService = couponCodeService;
            _mapper = mapper;
        }


        public async Task<ActionResult> Index()
        {
            var result = await _couponCodeService.GetAllAsync();
            return View(result);
        }


        public async Task<IActionResult> Create( )
        {
            return View();
        }

        [HttpPost, ParameterBasedOnFormName("Continue", "continueEditing")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create( CouponCodeVM  model , bool continueEditing = false)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Code = model.Code.Trim();

                    var result = _mapper.Map<CouponCode>(model);

                    var response = await _couponCodeService.AddAsync(result);
                    if (response)
                    {
                        if (continueEditing)
                        {
                            return RedirectToAction(nameof(Edit), new { id = result.Id });

                        }
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            return View(model);
        }

        public async Task<ActionResult> Edit(int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _couponCodeService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int id, CouponCodeVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    model.Code = model.Code.Trim();

                    var result = await _couponCodeService.UpdateAsync(model);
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

       
        public async Task<JsonResult> JsonDelete(   int id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _couponCodeService.DeleteAsync((int)id);
            if (result)
            {
               
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _couponCodeService.AnyAsync(id);
        }
    }
}
