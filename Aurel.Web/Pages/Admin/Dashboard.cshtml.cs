using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Admin;

public class DashboardModel : PageModel
{
    private readonly OrderService _orders;
    private readonly CatalogService _catalog;
    public DashboardModel(OrderService orders, CatalogService catalog) { _orders = orders; _catalog = catalog; }

    public decimal Revenue { get; private set; }
    public int OrderCount { get; private set; }
    public int PendingCount { get; private set; }
    public int LowStock { get; private set; }
    public List<(string Day, decimal Amount)> Trend { get; private set; } = new();
    public List<(string Name, decimal Amount)> TopProducts { get; private set; } = new();
    public List<Order> Recent { get; private set; } = new();

    public void OnGet()
    {
        var valid = _orders.All().Where(o => o.Status != "Cancelled").ToList();
        Revenue = valid.Sum(o => o.Total);
        OrderCount = valid.Count;
        PendingCount = valid.Count(o => o.Status is "Pending" or "Processing");
        LowStock = _catalog.All().Count(p => !p.IsPreorder && p.Stock <= 5);

        var today = DateTime.UtcNow.Date;
        Trend = Enumerable.Range(0, 7).Select(i => today.AddDays(i - 6))
            .Select(d => (d.ToString("ddd"), valid.Where(o => o.CreatedUtc.Date == d).Sum(o => o.Total))).ToList();

        TopProducts = valid.SelectMany(o => o.Items).GroupBy(i => i.Name)
            .Select(g => (g.Key, g.Sum(i => i.LineTotal))).OrderByDescending(x => x.Item2).Take(5).ToList();

        Recent = _orders.All().Take(6).ToList();
    }
}
