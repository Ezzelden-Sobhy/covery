using Application.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    public class SuccessController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IConfigurationService _configurationService;
        public SuccessController(IOrderService orderService, IConfigurationService configurationService)
        {
            _orderService = orderService;
            _configurationService = configurationService;
        }
        public async Task<IActionResult> Index(string language = "en")
        {
            var orderId = TempData["ConfirmedOrderId"] as int?;
            if (orderId.HasValue || orderId.Value != 0)
            {
                var orderDetails = await _orderService.GetOrderDetailsAsync(orderId.Value, language);
                ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
                return View(orderDetails);
            }

            ViewBag.currency = await _configurationService.GetCurrencyAsync(language);
            return View();
        }
    }
}
