using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using IoC;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class BlocksController : LoggedControllerBase
    {
        public IBlockService _BlockService;
        private IStringLocalizer<SharedResource> _localizer;
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;

        public BlocksController(IBlockService BlockService, IStringLocalizer<SharedResource> localizer, IMediator mediator, IHttpContextAccessor httpContext, UserManager<ApplicationUser> userManager, ILogger<BlocksController> logger)
            :base(BlockService,logger)
        {
            _BlockService = BlockService;
            _localizer = localizer;
            _mediator = mediator;
            _httpContext = httpContext;
            _userManager = userManager;

        }

        // GET: BlockController
        public async Task<ActionResult> Index(BlockType blockType)
        {
            ViewData["Title"] = _localizer[blockType.DisplayName()];
            ViewData["BlockType"] = blockType;

            var Blocks = await _BlockService.GetBlocksAsync(blockType);
            if (Blocks.Any())
            {
                
                return RedirectToAction("Edit", new { blockType, id = Blocks.Select(e => e.Id).FirstOrDefault() });
            }
           
            return RedirectToAction("Create", new { blockType });

             

            //return View(Blocks);

        }

        // GET: BlockController/Create
        public ActionResult Create(BlockType blockType)
        {
            ViewData["Main"] = _localizer[blockType.DisplayName()];
            ViewData["BlockType"] = blockType;

            return View();
        }

        // POST: BlockController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(BlockType blockType, Block Block)
        {
            ViewData["Main"] = _localizer[blockType.DisplayName()];
            ViewData["BlockType"] = blockType;

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _BlockService.AddBlockAsync(Block);
                    if (result)
                    {
                        if (blockType == BlockType.Contactus )
                        {
                            return RedirectToAction("Edit", new { blockType, id = Block.Id });
                        }

                       
                        return RedirectToAction(nameof(Index), new { blockType });

                       
                    }
                }
                catch
                {
                }

            }


            return View(Block);

        }

        // GET: BlockController/Edit/5
        public async Task<ActionResult> Edit(BlockType blockType, int id)
        {
            ViewData["BlockType"] = blockType;
            ViewData["Main"] = _localizer[blockType.DisplayName()];

            if (id == 0)
            {
                return NotFound();
            }
            var Block = await _BlockService.GetBlockAsync(blockType, id);

            if (Block == null)
            {
                return NotFound();

            }
            return View(Block);
        }

        // POST: BlockController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(BlockType blockType, int id, Block Block)
        {
            ViewData["Main"] = _localizer[blockType.DisplayName()];
            ViewData["BlockType"] = blockType;

            if (id != Block.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _BlockService.UpdateBlockAsync(Block);
                    if (result)
                    {
                        if (blockType == BlockType.Contactus )
                        {
                            return RedirectToAction("Edit", new { blockType, id = Block.Id });
                        }
                      
                     
                        return RedirectToAction(nameof(Index), new { blockType });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsBlockExist(Block.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }


            return View(Block);
        }

      
        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _BlockService.DeleteBlockAsync((int)id);
            if (result)
            {
              
              
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsBlockExist(int id)
        {
            return await _BlockService.BlockAnyAsync(id);
        }
    }
}
