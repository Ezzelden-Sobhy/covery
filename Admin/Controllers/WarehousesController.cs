using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Domain.Models;
using Domain.Models.OdooVM.Transaction;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(new string[] { "Admin", "Editor" })]
    public class WarehousesController : LoggedControllerBase
    {
        private readonly IWarehouseService _warehouseService;
        private readonly IMapper _mapper;
        private readonly IOdooService _odooService;
        private readonly IConfigurationService _configurationService;
        private readonly IWarehouseStockService _warehouseStockService;
        private readonly ICategoryService _categoryService;
        private readonly IOdooTransactionService _odooTransaction;


        public WarehousesController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMapper mapper, IWarehouseService warehouseService,
            IOdooService odooService, IConfigurationService configurationService,
            IWarehouseStockService warehouseStockService, ICategoryService categoryService, IOdooTransactionService odooTransaction)
            : base(warehouseService, mediator, httpContext, userManager)
        {
            _mapper = mapper;
            _warehouseService = warehouseService;
            _odooService = odooService;
            _configurationService = configurationService;
            _warehouseStockService = warehouseStockService;
            _categoryService = categoryService;
            _odooTransaction = odooTransaction;
        }

        #region CRUD Warehouse

        public async Task<IActionResult> Index()
        {
            ViewData["EnableSQSBTN"] = await _configurationService.SendDateToOdooManually();


            return View(await _warehouseService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(WarehouseVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _warehouseService.AddAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }
            }

            return View(model);
        }

        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var result = await _warehouseService.GetAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, WarehouseVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _warehouseService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsExist(model.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(model);
        }

        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");
            }

            var result = await _warehouseService.DeleteAsync((int)id);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _warehouseService.AnyAsync(id);
        }

        public async Task<IActionResult> SendSQS()
        {
            await _odooService.PushSQSNotification(OperationType.PushWarehouseSQS);
            return RedirectToAction(nameof(Index));
        }

        #endregion


        public async Task<ActionResult> Details(int id)
        {
            var categories = await _categoryService.GetWareHouseCategoryAsync();
            ViewBag.Categories = categories;
            ViewBag.warehouseId = id;
            return View();
        }

        public async Task<ActionResult> AddProductToWarehouse(int Id)
        {
            var categories = await _categoryService.GetWareHouseCategoryAsync();
            ViewBag.Categories = categories;
            ViewBag.warehouseId = Id;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetProductsByCategoryId(int? categoryId = null, string? searchText = null)
        {
            var products = await _warehouseStockService.GetProductsByCategoryId(categoryId, searchText);
            return PartialView("_ProductsList", products);
        }


        #region Get Warehouse Stock

        [HttpGet]
        public async Task<IActionResult> GetWarehouseProductsByCategoryId(int warehouseId, int? categoryId = null,
            string? txt = null)
        {
            if (warehouseId == 0 || categoryId == 0)
                return BadRequest();

            var response =
                await _warehouseStockService.GetWarehouseProductsByCategoryIdAsync(categoryId, warehouseId, txt);


            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedWarehouseStockByProductId(int warehouseId, int? productId = null,
            string? searchText = null)
        {
            if (warehouseId == 0)
                return PartialView("_WarehouseStock");

            var stocks =
                await _warehouseStockService.GetAssignedWarehouseStockByProductIdAsync(warehouseId, productId,
                    searchText);

            return PartialView("_WarehouseStock", stocks);
        }

        public async Task<JsonResult> DeleteAssignedWarehouseStockFromWarehouse(int id)
        {
            if (id == 0)
            {
                return Json("Failed");
            }

            var result = await _warehouseStockService.DeleteAssignedWarehouseStockFromWarehouseAsync((int)id);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }

        #endregion


        #region Add Product To Warehouse

        [HttpPost]
        public async Task<JsonResult> CreateStockForProductAttributeCombination(
            [FromForm] CreateWarehouseStockRequest request)
        {
            if (request.WarehouseId == 0 || request.ProductId == 0)
            {
                return Json(new { success = false, message = "Invalid request data." });
            }

            var result = await _warehouseStockService.CreateWarehouseStockForProductAttributeCombination(
                request.WarehouseId,
                request.ProductId,
                request.StockQuantity,
                request.ProductAttributeCombinationId);

            if (result.IsSuccess)
            {
                return Json(new { success = true, message = "Stock added successfully!" });
            }

            return Json(new { success = false, message = result.Message ?? "Failed to add stock." });
        }


        [HttpGet]
        public async Task<IActionResult> GetUnassignedProductAttributeCombinationByProductId(int warehouseId,
            int productId, string? searchText = null)
        {
            if (warehouseId == 0)
                return PartialView("Create_WarehouseStock");

            var stocks = await _warehouseStockService.GetProductStockOptionsAsync(warehouseId, productId, searchText);

            ViewBag.warehouseId = warehouseId;
            return PartialView("Create_WarehouseStock", stocks);
        }

        #endregion


        #region Update Warehouse Stock

        [HttpGet]
        public async Task<IActionResult> GetWarehouseStockById(int warehouseStockId)
        {
            if (warehouseStockId == 0)
                return BadRequest();


            var stock = await _warehouseStockService.GetWarehouseStockById(warehouseStockId);


            return Ok(stock);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateWarehouseStock(int warehouseStockId,
            [FromBody] WarehouseStockDto warehouseStockDto)
        {
            var result = await _warehouseStockService.UpdateWarehouseStock(warehouseStockId, warehouseStockDto);

            if (result.IsSuccess)
            {
                return Ok(new { message = result.Message });
            }

            return BadRequest(new { message = result.Message });
        }

        #endregion


        #region Odoo Transcation

        public IActionResult OdooTransactions()
        {
            return View(new OdooTransactionViewModel());
        }
        
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _odooTransaction.GetOdooTransactions(param);

                return new JsonResult(new JqueryDataTablesResult<OdooTransactionViewModel>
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


        public async Task<IActionResult> Excel()
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var Logs = await _odooTransaction.GetOdooTransactions(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<OdooTransactionViewModel>(Logs.Items, "OdooTransactions", "OdooTransactions");
        }

        #endregion
    }
}