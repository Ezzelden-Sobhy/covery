using Application.Service.Interface;
using Domain.Models.OdooVM;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin" })]

    public class OdooProductsController : Controller
    {
        private readonly IOdooService _odooService;


        public OdooProductsController(IOdooService odooService)
        {
            _odooService = odooService;
        }

        public IActionResult Index()
        {
            return View(new OdooProductDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadProducts([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooService.GetProductsDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<OdooProductDTVM>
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

        
        public IActionResult Variants(int id)
        {
            return View(new OdooProductVariantDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadVariants([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooService.GetProductVariantsDataTableAsync(param, id);

                return new JsonResult(new JqueryDataTablesResult<OdooProductVariantDTVM>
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
        public IActionResult Lines(int id, int variantId )
        {
            return View(new OdooProductVariantDTVM(){VariantId = variantId});
        }
        
        [HttpPost]
        public async Task<IActionResult> LoadLines([FromBody] JqueryDataTablesParameters param, int id, int variantId)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooService.GetProductVariantLinesDataTableAsync(param, id, variantId);

                return new JsonResult(new JqueryDataTablesResult<OdooProductVariantLineDTVM>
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
        public async Task<IActionResult> LoadProductsAjax()
        {
            var req = await _odooService.UpdateProductsFromOdooInDB();
            return Ok(new { status =req ? "success" : "error" });
        }

    }
}