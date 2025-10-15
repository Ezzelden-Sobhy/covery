using Admin.Controllers.Base;
using Application.Service.Interface;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Product;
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
    [RequiredRoles(new string[] { "Admin", "Editor", })]
    public class ProductGalleriesController : LoggedControllerBase
    {
        private readonly IProductGalleryService _productGalleryService ;
        private readonly UnitOfWork _uow;
        private readonly IMapper _mapper;
        public ProductGalleriesController( IMediator mediator, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext, UnitOfWork uow, IMapper mapper, IProductGalleryService  productGalleryService)  : base(productGalleryService, mediator, httpContext, userManager)
        {
            _uow = uow;
            _mapper = mapper;
            _productGalleryService = productGalleryService;
        }
        public IActionResult Index(int ProductId)
        {
            if (ProductId <= 0)
                return NotFound();
            ViewBag.ProductId = ProductId;
            var model = new ProductMediaLightVM { ProductId = ProductId };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param, int ProductId)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _productGalleryService.GetAllDataTable(param, ProductId);

                return new JsonResult(new JqueryDataTablesResult<ProductMediaVM>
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

        public async Task<ActionResult> GetGalleries(int ProductId)
        {
            if (ProductId <= 0)
                return NotFound();

            var gallery = await _productGalleryService.Get(ProductId);

            return PartialView("_Gallery", gallery);
        }
        public async Task<JsonResult> JsonPictureEdit(ProductMediaVM model)
        {
            var result = await _productGalleryService.Update(model);
            if (result)
            {
                return Json("Saved");
            }
            return Json("Failed");
        }
        [HttpPost]
        public async Task<IActionResult> AddImage(ProductMediaVM model, string image)
        {


            if (model != null && !string.IsNullOrWhiteSpace(image))
            {
                model.Picture = image;
            }

            var result = await _productGalleryService.Add(model);
            return Json(result);

        }

        public async Task<JsonResult> JsonPictureDelete(int id)
        {
            var result = await _productGalleryService.Delete(id);

            if (result)
                return Json("Saved");

            return Json("Failed");
        }

    }
}

