using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    public class FailedController : Controller
    {
        public FailedController()
        {
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> FailedPayment()
        {
            return View();
        }
    }
}
