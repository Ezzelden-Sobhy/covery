using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using AutoMapper;
using Domain.Models;
using IoC.Services.Filters;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class SectionsController : LoggedControllerBase
    {
        private readonly ISectionService _sectionService;
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public SectionsController(ISectionService sectionService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMapper mapper, IProductService productService)
            : base(sectionService, mediator, httpContext, userManager)
        {
            _sectionService = sectionService;
            _mapper = mapper;
            _productService = productService;
        }


        public async Task<ActionResult> Index()
        {
            var result = await _sectionService.GetAllAsync();
            return View(result);
        }
        
        
        
        public async Task<IActionResult> UpdateSectionFilter(int id )
        {
            if (id is > 0)
            {
                var productIds = await _productService.GetProductIdsBySectionId(id);
                List<ProductAttributeFilterMappingDto>? getAttributesAndValues = null;
                
                if (productIds != null)
                {
                    getAttributesAndValues = await _productService.GetProductAttributesFilterAsync(productIds);
                    var filterDate = JsonConvert.SerializeObject(getAttributesAndValues);
                    var result = await _sectionService.UpdateSectionFilterData(filterDate, id);
                    if (result)
                    {
                        return Json("Updated");
                    }
                }
                
            }          
            return Json("failed");
        }


        public async Task<IActionResult> Create( )
        {
            return View();
        }

        [HttpPost, ParameterBasedOnFormName("Continue", "continueEditing")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SectionVM  sectionVM, bool continueEditing = false)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var model = _mapper.Map<Domain.Models.Sections.Section>(sectionVM);
                    var result = await _sectionService.AddAsync(model);
                    if (result)
                    {
                        return continueEditing ? RedirectToAction(nameof(Edit), new { model.Id }) : RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }
            return View(sectionVM);
        }

        public async Task<ActionResult> Edit(int Id)
        {
            if (Id == 0)
            {
                return NotFound();
            }
            var result = await _sectionService.GetAsync(Id);
            if (result == null)
            {
                return NotFound();
            }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(  int id, SectionVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _sectionService.UpdateAsync(model);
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
            var result = await _sectionService.DeleteAsync((int)id);
            if (result)
            {
               
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _sectionService.AnyAsync(id);
        }
    }
}
