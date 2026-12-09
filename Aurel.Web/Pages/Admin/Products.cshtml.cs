using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Admin;

public class ProductsModel : PageModel
{
    private readonly CatalogService _catalog;
    public ProductsModel(CatalogService catalog) => _catalog = catalog;

    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();

    public void OnGet() => Products = _catalog.All();

    public IActionResult OnPostStock(int id, int stock)
    {
        TempData["Toast"] = _catalog.SetStock(id, stock) ? "Stock updated." : "Enter a stock level between 0 and 100000.";
        return RedirectToPage();
    }
}
