using Application.Service.Interface;
using Domain.Models.OdooVM;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin" })]
    public class OdooCategoriesController : Controller
    {
        private readonly IOdooService _odooService;


        public OdooCategoriesController(IOdooService odooService)
        {
            _odooService = odooService;
        }

        public IActionResult Index()
        {
            return View(new OdooCategoryDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadCategories()
        {
            var loadAttr = await _odooService.UpdateCategoryFromOdooInDB();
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
                var results = await _odooService.GetCategoriesDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<OdooCategoryDTVM>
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