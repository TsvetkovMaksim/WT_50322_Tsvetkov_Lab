using Tsvetkov.Domain.Entities;
using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tsvetkov.UI.Areas.Admin.Pages;

public class DeleteModel(IProductService productService) : PageModel
{
    public Dancer Dancer { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Танцор не найден.");
        Dancer = response.Data;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Танцор не найден.");
        Dancer = response.Data;
        try
        {
            await productService.DeleteProductAsync(id);
            return RedirectToPage("./Index");
        }
        catch (HttpRequestException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (TaskCanceledException) { ModelState.AddModelError(string.Empty, "API не ответил. Повторите попытку."); }
        return Page();
    }
}
