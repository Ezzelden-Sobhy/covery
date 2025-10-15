using Application.Service.Interface;
using Domain.Models.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly IBlockService _blockService;
        public AboutUsController(IBlockService blockService)
        {
            _blockService = blockService;
        }

        public async Task<IActionResult> Index(string language)
        {
            var block = await _blockService.GetAPIBlockVMAsync(BlockType.AboutUs , language);
            return View(block);
        }
    }
}
