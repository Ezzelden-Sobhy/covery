using Application.Service.Interface;
using Domain.Models.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    public class RefundPolicyController : Controller
    {
        private readonly IBlockService _blockService;
        public RefundPolicyController(IBlockService blockService)
        {
            _blockService = blockService;
        }
        public async Task<IActionResult> Index(string language)
        {
            var block = await _blockService.GetAPIBlockVMAsync(BlockType.RefundPolicy, language);
            return View(block);
        }
    }
}
