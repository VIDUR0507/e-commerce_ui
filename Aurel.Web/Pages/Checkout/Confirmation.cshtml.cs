using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Checkout;

public class ConfirmationModel : PageModel
{
    private readonly OrderService _orders;
    public ConfirmationModel(OrderService orders) => _orders = orders;

    public Order Order { get; private set; } = null!;

    public IActionResult OnGet(string id)
    {
        // Only the browser session that placed the order (or an admin) may view it.
        var last = HttpContext.Session.GetString("aurel.lastOrder");
        if (!User.IsInRole("Admin") && !string.Equals(last, id, StringComparison.OrdinalIgnoreCase)) return NotFound();
        var order = _orders.Find(id);
        if (order is null) return NotFound();
        Order = order;
        return Page();
    }
}
