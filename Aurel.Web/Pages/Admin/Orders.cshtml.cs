using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Admin;

public class OrdersModel : PageModel
{
    private readonly OrderService _orders;
    public OrdersModel(OrderService orders) => _orders = orders;

    public IReadOnlyList<Order> Orders { get; private set; } = Array.Empty<Order>();
    public string[] Statuses => OrderService.Statuses;

    public void OnGet() => Orders = _orders.All();

    public IActionResult OnPostStatus(string id, string status)
    {
        TempData["Toast"] = _orders.SetStatus(id, status) ? $"Order {id} marked {status}." : "That change isn't allowed.";
        return RedirectToPage();
    }
}
