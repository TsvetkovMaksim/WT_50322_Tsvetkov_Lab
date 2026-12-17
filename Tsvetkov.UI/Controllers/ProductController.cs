using Microsoft.AspNetCore.Mvc;
using Tsvetkov.UI.Services;

namespace Tsvetkov.UI.Controllers
{
    public class ProductController(
        ICategoryService categoryService,
        IProductService productService) : Controller
    {
        public async Task<IActionResult> Index(string? category)
        {
            var categoriesResponse =
                await categoryService.GetCategoryListAsync();

            if (!categoriesResponse.Success)
                return NotFound(categoriesResponse.ErrorMessage);

            ViewData["categories"] = categoriesResponse.Data;

            var currentCategory = category == null
                ? "Все"
                : categoriesResponse.Data.FirstOrDefault(c =>
                    c.NormalizedName == category)?.Name;

            ViewData["currentCategory"] = currentCategory;

            var productResponse =
                await productService.GetProductListAsync(category);

            if (!productResponse.Success)
                return NotFound(productResponse.ErrorMessage);

            return View(productResponse.Data.Items);
        }
    }
}