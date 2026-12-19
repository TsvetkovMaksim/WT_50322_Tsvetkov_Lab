using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Tsvetkov.UI.Areas.Admin.Pages;

public class EditModel(ICategoryService categoryService, IProductService productService)
    : DancerFormPageModel(categoryService)
{
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Танцор не найден.");
        Dancer = DancerInput.FromEntity(response.Data);
        CurrentImage = response.Data.Image;
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Танцор не найден.");
        CurrentImage = response.Data.Image;
        await LoadCategoriesAsync();
        await ValidateImageAsync();
        if (!ModelState.IsValid) return Page();
        try
        {
            await productService.UpdateProductAsync(id, Dancer.ToEntity(id, CurrentImage), Image);
            return RedirectToPage("./Index");
        }
        catch (HttpRequestException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (TaskCanceledException) { ModelState.AddModelError(string.Empty, "API не ответил. Повторите попытку."); }
        return Page();
    }
}
