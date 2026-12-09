using System.Text.Json;
using Aurel.Web.Models;

namespace Aurel.Web.Services;

/// <summary>Session-backed cart. Only slug, finish and quantity are stored; prices are always re-read from the catalogue.</summary>
public class CartService
{
    private const string Key = "aurel.cart";
    private readonly IHttpContextAccessor _http;
    private readonly CatalogService _catalog;
    private readonly int _maxQty;

    public CartService(IHttpContextAccessor http, CatalogService catalog, IConfiguration config)
    {
        _http = http;
        _catalog = catalog;
        _maxQty = config.GetValue("Store:MaxQuantityPerLine", 10);
    }

    private ISession Session => _http.HttpContext!.Session;

    private List<CartLine> Load()
    {
        var json = Session.GetString(Key);
        if (string.IsNullOrEmpty(json)) return new();
        try { return JsonSerializer.Deserialize<List<CartLine>>(json) ?? new(); }
        catch (JsonException) { return new(); }
    }

    private void Save(List<CartLine> lines) => Session.SetString(Key, JsonSerializer.Serialize(lines));

    public int Count => Load().Sum(l => l.Qty);

    public bool Add(string slug, string? finish, int qty)
    {
        var product = _catalog.BySlug(slug);
        if (product is null || !product.Purchasable) return false;
        var f = ResolveFinish(product, finish);
        var lines = Load();
        var line = lines.FirstOrDefault(l => l.Slug == product.Slug && l.Finish == f.Name);
        if (line is null) lines.Add(new CartLine { Slug = product.Slug, Finish = f.Name, Qty = Clamp(qty) });
        else line.Qty = Clamp(line.Qty + qty);
        Save(lines);
        return true;
    }

    public void Update(string slug, string finish, int qty)
    {
        var lines = Load();
        var line = lines.FirstOrDefault(l => l.Slug == slug && l.Finish == finish);
        if (line is null) return;
        if (qty <= 0) lines.Remove(line); else line.Qty = Clamp(qty);
        Save(lines);
    }

    public void Remove(string slug, string finish) => Update(slug, finish, 0);

    public void Clear() => Session.Remove(Key);

    /// <summary>Resolves stored lines against the live catalogue, dropping unknown products and clamping to stock.</summary>
    public List<CartLineView> Resolve()
    {
        var result = new List<CartLineView>();
        foreach (var l in Load())
        {
            var p = _catalog.BySlug(l.Slug);
            if (p is null || !p.Purchasable) continue;
            var f = ResolveFinish(p, l.Finish);
            var qty = l.Qty;
            string? issue = null;
            if (!p.IsPreorder && qty > p.Stock)
            {
                qty = p.Stock;
                issue = $"Only {p.Stock} available — quantity adjusted.";
            }
            result.Add(new CartLineView { Product = p, Finish = f.Name, FinishHex = f.Hex, Qty = qty, Issue = issue });
        }
        return result;
    }

    private int Clamp(int qty) => Math.Clamp(qty, 1, _maxQty);

    private static Finish ResolveFinish(Product p, string? name) =>
        p.Finishes.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? p.Finishes[0];
}
