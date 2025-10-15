using Application.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Front.Components
{
    [ViewComponent(Name = "ArCategoryList")]
    public class ArCategoryListController : ViewComponent
    {
       private readonly ICategoryService _categoryService;

        public ArCategoryListController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? language = null)
        {
            var categories = await _categoryService.GetCategorySidebarAsync(language);
            return View(categories);
        }
    }

   
}