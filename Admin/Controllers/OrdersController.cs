using Admin.Controllers.Base;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.ViewModels.Order;
using Domain.Models;
using Domain.Models.Order;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class OrdersController : LoggedControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IConfigurationService _configurationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOdooService _odooService;

        public OrdersController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IOrderService orderService, IConfigurationService configurationService,
            IOdooService odooService)
            : base(orderService, mediator, httpContext, userManager)
        {
            _orderService = orderService;
            _configurationService = configurationService;
            _odooService = odooService;
            _httpContextAccessor = httpContext;
        }

        public async Task<IActionResult> Index()
        {
            return View(new OrderDataTable());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param, OrderFilterVM? filterVM)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _orderService.GetDataTableAsync(param, filterVM);

                return new JsonResult(new JqueryDataTablesResult<OrderDataTable>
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

        public async Task<IActionResult> Excel(OrderFilterVM filterVM)
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));
            var orders =
                await _orderService.GetDataTableAsync(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param),
                    filterVM);

            return new JqueryDataTablesExcelResult<OrderDataTable>(orders.Items, "Orders", "Orders");
        }

        public async Task<IActionResult> Details(int id)
        {
            var orderDetails = await _orderService.GetOrderDetailsAsync(id, "en");
            ViewBag.currency = await _configurationService.GetCurrencyAsync("en");

            return View(orderDetails);
        }

        [HttpPost]
        public async Task<IActionResult> SendToOdoo(int id)
        {
            if (id > 0)
            {
                var result = await _odooService.SendOrderToOdoo(id);
                return Json(result.result ? "success" : "failed");
            }

            return Json("failed");
        }

        [HttpPost]
        public async Task<IActionResult> CancelInOdoo(string? id)
        {
            if (id != null)
            {
                var result = await _odooService.CancelOrderInOdoo(id);
                await _orderService.UpdateByOdooIdAndOdooCancelStatus(id, result);
                return Json(result ? "success" : "failed");
            }

            return Json("failed");
        }

        
        [HttpPost]
        public async Task<IActionResult> ReturnInOdoo(string? id)
        {
            if (id != null)
            {
                var result = await _odooService.CancelOrderInOdoo(id);
                await _orderService.UpdateByOdooIdAndOdooCancelStatus(id, result);
                return Json(result ? "success" : "failed");
            }

            return Json("failed");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus orderStatus)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _orderService.UpdateStatusAsync(orderId, userId, orderStatus);

                return RedirectToAction("Details", new { id = orderId });
            }
            catch
            {
                return Json(new { error = "Internal Server Error" });
            }
        }
    }
}