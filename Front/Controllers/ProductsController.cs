using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Product;
using Application.ViewModels.TopFilter;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Data.Service;

namespace Front.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductPageService  _productPageService;
        private readonly IProductService   _productService;
        private readonly IProductReviewService    _productReviewService;
        private readonly ITagService     _tagService;
        private readonly IUserFavoriteService    _userFavoriteService;
        private readonly IConfigurationService _configurationService;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductsController(IProductPageService productPageService, IProductService productService, IHttpContextAccessor httpContextAccessor, IUserFavoriteService userFavoriteService,  IProductReviewService productReviewService, ITagService tagService, IConfigurationService configurationService)
        {
            _productPageService = productPageService;
            _productService = productService;
            _httpContextAccessor = httpContextAccessor;
            _userFavoriteService = userFavoriteService;
            _productReviewService = productReviewService;
            _tagService = tagService;
            _configurationService = configurationService;
        }


        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(string language, SortBy sortBy, int? catIds = null, int? setId = null, string? search = null  , int? p = 1, int? pageSize = 12, List<string>? filterNames = null, int? t = null )
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.enableCart = await _configurationService.EnableCartAsync();

            var listCatIds = new List<int>();
            if (catIds != null)
                listCatIds.Add(catIds.Value);
            else
            {
                listCatIds = null;
            }
            var products = await _productPageService.ProductPageAsync(language, sortBy,  listCatIds , setId, search, userId , p, pageSize, filterNames, t);


            ViewBag.sortBy = sortBy;
            ViewBag.catIds = catIds;
            ViewBag.setId = setId;
            ViewBag.Search = search;
            ViewBag.t = t;
            ViewBag.filterNames = filterNames;

            products.PageSize = pageSize ?? 12;


            return View(products);
        }


        [HttpGet]
        public async Task<IActionResult> FilterProducts(string language, SortBy sortBy, List<int>? catIds = null, int? setId = null, string? search = null, int? p = 1, int? pageSize = 12, List<string>? filterNames = null, int? t = null)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.enableCart = await _configurationService.EnableCartAsync();

            var products = await _productPageService.ProductPageAsync(language, sortBy, catIds, setId, search, userId, p, pageSize.Value, filterNames, t);

            ViewBag.sortBy = sortBy;
            ViewBag.catIds = catIds;
            ViewBag.setId = setId;
            ViewBag.Search = search;
            ViewBag.t = t;
            ViewBag.filterNames = filterNames;
            ViewBag.Count = products.Total;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = p;

            return PartialView("_Products", products.Products);
        }

        #endregion


        #region ProductDetails
        public async Task<IActionResult> ProductDetails(string language, int Id)
        {
            if (Id == 0)
                return NotFound();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.enableCart = await _configurationService.EnableCartAsync();

            var productDetails = await _productService.GetProductDetailsAsync(Id, language, userId);
            if (productDetails == null)
                return View(productDetails);

            ViewBag.CategoryIdsUrl = GenerateCategoryIdsUrl(language, productDetails.catIds ?? new List<int>());
            
            // Set SEO metadata from productDetails to ViewData
            ViewData["Title"] = productDetails.MetaTitle;
            ViewData["MetaDescription"] = productDetails.MetaDescription;
            ViewData["MetaKeywords"] = productDetails.MetaKeywords;

            // Set social image if available
            if (!string.IsNullOrEmpty(productDetails.Picture))
            {
                ViewData["SocialPicture"] = Config.ImageflowS3Key + productDetails.Picture;
            }
            return View(productDetails);
        }
        private string GenerateCategoryIdsUrl(string language, List<int> catIds)
        {
            var baseUrl = Url.Action("Index", "Products", new { language });
            var query = string.Join("&", catIds.Select(id => $"catIds={id}"));
            return $"{baseUrl}?{query}";
        }

        [HttpPost]
        public async Task<IActionResult> CalculatePrice([FromBody] PriceCalculationRequest request)
        {
            if (request == null || request.ProductId == 0)
                return NoContent();

            var (price, availability) = await _productService.CalculateProductPriceAsync(request.ProductId, request.SelectedAttributeValueIds);

            var viewModel = new PriceViewModel
            {
                Price = price,
                Availability = availability
            };

            return PartialView("_PricePartial", viewModel);
        }


        [HttpPost]
        public async Task<JsonResult> SubmitReview(string language, [FromBody] ProductReviewVM model)
        {

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
        
                return Json("Usernotauthenticated"); 

            if (ModelState.IsValid || (string.IsNullOrEmpty(model.Note) ))
                return Json("InvalidData");

            model.UserId = userId;


            var result = await _productReviewService.AddAsync(model);
            if (result)
               return Json("Success");
            
            return Json("Failed");
        }



        #endregion


        #region Get Filters 

        [HttpPost]
        public async Task<IActionResult> LoadProductFilters(int? catIds = null, int? setId = null)
        {
            var productAttributes = await _productService.GetProductAttributesFilterAsync(catIds, setId);

            return PartialView("_SideFilter", productAttributes);
        }
        [HttpPost]
        public async Task<IActionResult> GeProductTags(string language = "en")
        {
            var tags = await _tagService.GetAllLightAsync(language);

            return PartialView("_ProductTag", tags);
        }

        #endregion


        #region Change Favorite Status
        [HttpPost]
        public async Task<IActionResult> ChangeFavoriteStatus(int Id)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Json("UserNotAuthenticated");

            var response = await _userFavoriteService.ChangeFavoriteStatus(userId, Id);

            return Json(new { success = response });
        }

        #endregion




    }
}
