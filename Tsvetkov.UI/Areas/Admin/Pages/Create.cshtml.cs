using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Tsvetkov.UI.Areas.Admin.Pages;

public class CreateModel(ICategoryService categoryService, IProductService productService)
    : DancerFormPageModel(categoryService)
{
    public async Task OnGetAsync() => await LoadCategoriesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadCategoriesAsync();
        await ValidateImageAsync();
        if (!ModelState.IsValid) return Page();
        var response = await productService.CreateProductAsync(Dancer.ToEntity(), Image);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать танцора.");
            return Page();
        }
        return RedirectToPage("./Index");
    }
}
