using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly CartService _cart;
    private readonly CatalogService _catalog;
    private readonly PricingService _pricing;

    public IndexModel(CartService cart, CatalogService catalog, PricingService pricing)
    {
        _cart = cart; _catalog = catalog; _pricing = pricing;
    }

    public List<CartLineView> Lines { get; private set; } = new();
    public Totals Totals { get; private set; } = new(0, 0, 0, 0, 0);

    public void OnGet()
    {
        Lines = _cart.Resolve();
        Totals = _pricing.Calculate(Lines);
    }

    public IActionResult OnPostAdd(string slug, string? finish, int qty = 1)
    {
        if (_cart.Add(slug, finish, qty))
        {
            var name = _catalog.BySlug(slug)?.Name;
            TempData["Toast"] = $"{name} added to your bag.";
        }
        else TempData["Toast"] = "That product isn't available right now.";
        return RedirectToPage();
    }

    public IActionResult OnPostUpdate(string slug, string finish, int qty)
    {
        _cart.Update(slug, finish, qty);
        return RedirectToPage();
    }

    public IActionResult OnPostRemove(string slug, string finish)
    {
        _cart.Remove(slug, finish);
        TempData["Toast"] = "Item removed from your bag.";
        return RedirectToPage();
    }
}
