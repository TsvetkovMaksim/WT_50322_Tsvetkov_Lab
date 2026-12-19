using Tsvetkov.Domain.Entities;
using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tsvetkov.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class IndexModel(IProductService productService) : PageModel
{
    public List<Dancer> Dancer { get; private set; } = new();
    public int CurrentPage { get; private set; } = 1;
    public int TotalPages { get; private set; } = 1;
    public string? ErrorMessage { get; private set; }
    public async Task OnGetAsync(int pageNo = 1)
    {
        var response = await productService.GetProductListAsync(null, pageNo);
        if (response.Data != null)
        {
            Dancer = response.Data.Items;
            CurrentPage = response.Data.CurrentPage;
            TotalPages = response.Data.TotalPages;
        }
        if (!response.Success) ErrorMessage = response.ErrorMessage;
    }
}
