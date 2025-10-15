using System.Security.Claims;
using Application.Service.Interface;
using Domain.Models.OdooVM;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin" })]
    public class OdooShippingMethodsController : Controller
    {
        private readonly IOdooService _odooService;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public OdooShippingMethodsController(IOdooService odooService, IHttpContextAccessor httpContextAccessor)
        {
            _odooService = odooService;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            return View(new OdooShippingMethodDTVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadShippingMethods()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            var loadAttr = await _odooService.GetShippingMethods_API(userId, ipAddress);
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
                var results = await _odooService.GetShippingMethodsDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<OdooShippingMethodDTVM>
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