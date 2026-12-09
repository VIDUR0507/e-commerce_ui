using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Shop;

public class IndexModel : PageModel
{
    private readonly CatalogService _catalog;
    public IndexModel(CatalogService catalog) => _catalog = catalog;

    [BindProperty(SupportsGet = true)] public string? Category { get; set; }
    [BindProperty(SupportsGet = true, Name = "q")] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public bool InStock { get; set; }
    [BindProperty(SupportsGet = true)] public int? Min { get; set; }
    [BindProperty(SupportsGet = true)] public int? Max { get; set; }

    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();
    public IReadOnlyList<string> Categories => _catalog.Categories;
    public bool HasFilters => !string.IsNullOrWhiteSpace(Category) || !string.IsNullOrWhiteSpace(Q) || InStock || Min.HasValue || Max.HasValue;

    public void OnGet()
    {
        Products = _catalog.Query(new ShopQuery(Category, Q, InStock, Min, Max, Sort));
    }
}
