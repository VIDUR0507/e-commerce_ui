using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Shop;

public class ProductModel : PageModel
{
    private readonly CatalogService _catalog;
    public ProductModel(CatalogService catalog) => _catalog = catalog;

    public Product Product { get; private set; } = null!;
    public IReadOnlyList<Product> Related { get; private set; } = Array.Empty<Product>();

    public IActionResult OnGet(string slug)
    {
        var p = _catalog.BySlug(slug);
        if (p is null) return NotFound();
        Product = p;
        Related = _catalog.Related(p);
        return Page();
    }
}
