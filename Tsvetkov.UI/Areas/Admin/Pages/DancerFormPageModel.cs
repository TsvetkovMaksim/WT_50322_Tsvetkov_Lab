using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tsvetkov.UI.Areas.Admin.Pages;

public abstract class DancerFormPageModel(ICategoryService categoryService) : PageModel
{
    [BindProperty]
    public DancerInput Dancer { get; set; } = new();
    [BindProperty]
    public IFormFile? Image { get; set; }
    public SelectList Categories { get; private set; } = new(Array.Empty<object>());
    public string? CurrentImage { get; protected set; }

    protected async Task LoadCategoriesAsync()
    {
        var response = await categoryService.GetCategoryListAsync();
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось загрузить группы.");
            return;
        }
        Categories = new SelectList(response.Data, "Id", "Name", Dancer.CategoryId);
        if (Dancer.CategoryId != 0 && !response.Data.Any(c => c.Id == Dancer.CategoryId))
            ModelState.AddModelError("Dancer.CategoryId", "Выберите существующую группу.");
    }

    protected async Task ValidateImageAsync()
    {
        if (Image == null) return;
        if (Image.Length == 0 || Image.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(Image), "Выберите изображение размером от 1 байта до 5 МБ.");
            return;
        }
        using var buffer = new MemoryStream();
        await Image.CopyToAsync(buffer);
        if (DancerImage.GetContentType(buffer.ToArray()) == null)
            ModelState.AddModelError(nameof(Image), "Выберите изображение PNG, JPEG, GIF или WebP.");
    }
}
