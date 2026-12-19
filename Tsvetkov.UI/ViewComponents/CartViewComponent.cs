using Tsvetkov.Domain.Models;
using Tsvetkov.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Tsvetkov.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View(HttpContext.Session.Get<Cart>("cart"));
}
