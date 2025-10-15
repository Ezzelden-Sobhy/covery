using System.Security.Claims;
using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Order.Return;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin"})]
    public class ReturnOrderRequestsController : LoggedControllerBase
    {
        private readonly IReturnOrderService _returnOrderService;
        private readonly IHttpContextAccessor _httpContextAccessor;
   

        public ReturnOrderRequestsController( IReturnOrderService returnOrderService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IHttpContextAccessor httpContextAccessor)
            : base(returnOrderService, mediator, httpContext, userManager)
        {
            _returnOrderService = returnOrderService;
            _httpContextAccessor = httpContextAccessor;
        }

        
        public IActionResult Index()
        {
            return View(new ReturnOrderDatatable());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _returnOrderService.GetReturnRequests(param);

                return new JsonResult(new JqueryDataTablesResult<ReturnOrderDatatable>
                {
                    Draw = param.Draw,
                    Data = results?.Items ?? new List<ReturnOrderDatatable>(),
                    RecordsFiltered = results?.TotalSize ?? 0,
                    RecordsTotal = results?.TotalSize ?? 0
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }
        

        public async Task<IActionResult> Excel()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var Logs = await _returnOrderService.GetReturnRequests(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<ReturnOrderDatatable>(Logs.Items, "ReturnOrders", "ReturnOrders");
        }


        public async Task<IActionResult> PrintTable()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var Logs = await _returnOrderService.GetReturnRequests(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<ReturnOrderDatatable>(Logs.Items, "ReturnOrders", "ReturnOrders");
        }
        
        public async Task<IActionResult> UsersPrintTable()
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _returnOrderService.GetReturnRequests(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return PartialView("_LogsPrintTable", results?.Items ?? new List<ReturnOrderDatatable>());
        }
        
        
        [HttpPost]
        public async Task<IActionResult> ConfirmAndSendToOdoo(int id)
        {
            if (id > 0)
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _returnOrderService.ConfirmAndSendToOdoo(id, userId);
                return Json(result.Item1 ? "success" : new { status = "failed", message =result.Item2 });
            }

            return Json("failed");
        }
        
        
        [HttpPost]
        public async Task<IActionResult> CancelRequest(int id)
        {
            if (id > 0)
            {
                var result = await _returnOrderService.CancelRequest(id);
                return Json(result ? "success" : "failed");
            }

            return Json("failed");
        }
    }
}
