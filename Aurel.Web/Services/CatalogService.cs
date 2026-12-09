using Aurel.Web.Models;

namespace Aurel.Web.Services;

public record ShopQuery(string? Category, string? Q, bool InStock, int? Min, int? Max, string? Sort);

/// <summary>
/// In-memory catalogue seeded with the products from the design mockups.
/// Replace with an EF Core / SQL Server backed implementation (see README) without touching the pages.
/// </summary>
public class CatalogService
{
    private readonly object _lock = new();
    private readonly List<Product> _products = Seed();

    public CatalogService(IWebHostEnvironment env)
    {
        // Pick up real product photos dropped into wwwroot/images/products as {slug}-1.jpg, {slug}-2.webp, ...
        var root = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        var dir = Path.Combine(root, "images", "products");
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".avif" };
        if (!Directory.Exists(dir)) return;
        foreach (var p in _products)
        {
            p.Images = Directory.GetFiles(dir, p.Slug + "-*.*")
                .Where(f => allowed.Contains(Path.GetExtension(f)))
                .Select(Path.GetFileName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .Select(n => "/images/products/" + n).ToList()!;
        }
    }

    public IReadOnlyList<string> Categories => new[] { "Audio", "Wearables", "Mobile" };

    public IReadOnlyList<Product> All()
    {
        lock (_lock) return _products.ToList();
    }

    public Product? BySlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;
        lock (_lock) return _products.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
    }

    public Product? BySku(string sku)
    {
        lock (_lock) return _products.FirstOrDefault(p => p.Sku == sku);
    }

    public IReadOnlyList<Product> Featured(int take = 4) => All().Where(p => p.Featured).Take(take).ToList();

    public IReadOnlyList<Product> Related(Product product, int take = 3) =>
        All().Where(p => p.Id != product.Id)
             .OrderByDescending(p => p.Category == product.Category)
             .Take(take).ToList();

    public IReadOnlyList<Product> Query(ShopQuery q)
    {
        IEnumerable<Product> items = All();
        if (!string.IsNullOrWhiteSpace(q.Category))
            items = items.Where(p => p.Category.Equals(q.Category, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(q.Q))
        {
            var term = q.Q.Trim();
            items = items.Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                                  || p.Descriptor.Contains(term, StringComparison.OrdinalIgnoreCase)
                                  || p.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        if (q.InStock) items = items.Where(p => p.InStock);
        if (q.Min is { } min) items = items.Where(p => p.Price >= min);
        if (q.Max is { } max) items = items.Where(p => p.Price <= max);

        items = q.Sort switch
        {
            "price-asc" => items.OrderBy(p => p.Price),
            "price-desc" => items.OrderByDescending(p => p.Price),
            "name" => items.OrderBy(p => p.Name),
            _ => items.OrderByDescending(p => p.Featured).ThenBy(p => p.Id)
        };
        return items.ToList();
    }

    /// <summary>Atomically checks and decrements stock for all lines, or changes nothing.</summary>
    public bool TryReserve(IEnumerable<(string Slug, int Qty)> lines, out string? error)
    {
        error = null;
        var wanted = lines.GroupBy(l => l.Slug, StringComparer.OrdinalIgnoreCase)
                          .Select(g => (Slug: g.Key, Qty: g.Sum(x => x.Qty))).ToList();
        lock (_lock)
        {
            foreach (var (slug, qty) in wanted)
            {
                var p = _products.FirstOrDefault(x => x.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
                if (p is null) { error = "An item in your bag is no longer available."; return false; }
                if (!p.IsPreorder && p.Stock < qty)
                {
                    error = $"Only {p.Stock} of {p.Name} left in stock.";
                    return false;
                }
            }
            foreach (var (slug, qty) in wanted)
            {
                var p = _products.First(x => x.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
                if (!p.IsPreorder) p.Stock -= qty;
            }
        }
        return true;
    }

    public void Restock(string sku, int qty)
    {
        lock (_lock)
        {
            var p = _products.FirstOrDefault(x => x.Sku == sku);
            if (p is { IsPreorder: false }) p.Stock += qty;
        }
    }

    public bool SetStock(int id, int stock)
    {
        if (stock < 0 || stock > 100000) return false;
        lock (_lock)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p is null) return false;
            p.Stock = stock;
            return true;
        }
    }

    private static List<Product> Seed()
    {
        var gold = new Finish("Champagne", "#C7A46A");
        var graphite = new Finish("Graphite", "#3A424C");
        var silver = new Finish("Silver", "#C9CDD2");
        var midnight = new Finish("Midnight", "#1E2A3A");
        return new List<Product>
        {
            new() { Id = 1, Slug = "studio-one", Sku = "AU-AUD-S1", Name = "Studio One", Category = "Audio", Kind = "headphones",
                Descriptor = "Wireless over-ear headphones", Price = 12990, Stock = 24, Featured = true,
                Description = "Designed for immersive listening with balanced sound and all-day comfort.",
                Finishes = { gold, graphite, silver },
                Specs = { "40mm dynamic drivers", "Active noise cancellation", "Up to 40 hours playback", "Bluetooth 5.3 and USB-C audio", "Memory-foam cushions" } },
            new() { Id = 2, Slug = "time-02", Sku = "AU-WER-T2", Name = "Time / 02", Category = "Wearables", Kind = "watch",
                Descriptor = "Smart watch", Price = 18500, Stock = 15, Featured = true,
                Description = "A refined smart watch with an always-on display, precise health sensing and a week-long battery.",
                Finishes = { gold, graphite, silver },
                Specs = { "1.4in always-on AMOLED display", "Heart-rate and sleep tracking", "Up to 7 days battery", "5 ATM water resistance", "Sapphire-coated glass" } },
            new() { Id = 3, Slug = "aurel-mini", Sku = "AU-AUD-MN", Name = "Aurel Mini", Category = "Audio", Kind = "speaker",
                Descriptor = "Portable speaker", Price = 6490, Stock = 40, Featured = true,
                Description = "Room-filling sound in a compact aluminium body that fits any bag.",
                Finishes = { graphite, gold },
                Specs = { "360-degree sound", "IP67 dust and water resistance", "Up to 18 hours playback", "USB-C fast charging" } },
            new() { Id = 4, Slug = "studio-pro", Sku = "AU-AUD-SP", Name = "Studio Pro", Category = "Audio", Kind = "headphones",
                Descriptor = "Over-ear headphones", Price = 21990, Stock = 8, Featured = true,
                Description = "Our flagship over-ear headphones with adaptive noise cancellation and lossless wireless audio.",
                Finishes = { graphite, silver, midnight },
                Specs = { "50mm beryllium-coated drivers", "Adaptive noise cancellation", "Lossless wireless audio", "Up to 50 hours playback" } },
            new() { Id = 5, Slug = "time-03", Sku = "AU-WER-T3", Name = "Time / 03", Category = "Wearables", Kind = "watch",
                Descriptor = "Smart watch", Price = 22500, Stock = 0, IsPreorder = true,
                Description = "The next generation of Time, with a titanium case and dual-band GPS. Available to pre-order.",
                Finishes = { silver, graphite },
                Specs = { "Titanium case", "Dual-band GPS", "ECG and blood-oxygen sensing", "Up to 10 days battery" } },
            new() { Id = 6, Slug = "aurel-go", Sku = "AU-MOB-GO", Name = "Aurel Go", Category = "Mobile", Kind = "device",
                Descriptor = "Compact device", Price = 4990, Stock = 60,
                Description = "A pocketable companion for calls, navigation and everyday connection.",
                Finishes = { graphite, gold },
                Specs = { "5.5in bright display", "Two-day battery", "Dual SIM", "USB-C" } },
        };
    }
}
