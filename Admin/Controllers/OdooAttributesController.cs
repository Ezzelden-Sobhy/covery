using Application.Service.Interface;
using Domain.Models.OdooVM;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin" })]
    public class OdooAttributesController : Controller
    {
        private readonly IOdooService _odooService;


        public OdooAttributesController(IOdooService odooService)
        {
            _odooService = odooService;
        }

        public IActionResult Index()
        {
            return View(new OdooProductAttributeDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadAttributes()
        {
            var loadAttr = await _odooService.UpdateAttributesFromOdooInDB();
            if (!loadAttr)
            {
                return Ok(new { status = "error" });
            }

            return Ok(new { status = "success" });
        }


        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooService.GetAttributesDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<OdooProductAttributeDTVM>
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
        
        
        
        public IActionResult Values(int id)
        {
            return View(new OdooProductAttributeValueDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTableValue([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooService.GetAttributeValuesDataTableAsync(param, id);

                return new JsonResult(new JqueryDataTablesResult<OdooProductAttributeValueDTVM>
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
    }
}