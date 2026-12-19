using Tsvetkov.Domain.Entities;
using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tsvetkov.UI.Areas.Admin.Pages;

public class DetailsModel(IProductService productService) : PageModel
{
    public Dancer Dancer { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Танцор не найден.");
        Dancer = response.Data;
        return Page();
    }
}
