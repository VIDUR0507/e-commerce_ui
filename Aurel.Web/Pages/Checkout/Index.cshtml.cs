using System.ComponentModel.DataAnnotations;
using Aurel.Web.Models;
using Aurel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurel.Web.Pages.Checkout;

public class IndexModel : PageModel
{
    private readonly CartService _cart;
    private readonly PricingService _pricing;
    private readonly OrderService _orders;

    public IndexModel(CartService cart, PricingService pricing, OrderService orders)
    {
        _cart = cart; _pricing = pricing; _orders = orders;
    }

    public class InputModel
    {
        [Required, EmailAddress, StringLength(160), Display(Name = "Email address")]
        public string Email { get; set; } = "";

        [Required, StringLength(100), Display(Name = "Full name")]
        public string FullName { get; set; } = "";

        [Required, RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number."), Display(Name = "Phone number")]
        public string Phone { get; set; } = "";

        [Required, StringLength(250)]
        public string Address { get; set; } = "";

        [Required, StringLength(80)]
        public string City { get; set; } = "";

        [Required, StringLength(80)]
        public string State { get; set; } = "";

        [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "Enter a valid 6-digit PIN code."), Display(Name = "PIN code")]
        public string Pin { get; set; } = "";

        [Required, RegularExpression("^(UPI|Cards|Net banking)$", ErrorMessage = "Choose a payment method."), Display(Name = "Payment method")]
        public string PaymentMethod { get; set; } = "UPI";
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<CartLineView> Lines { get; private set; } = new();
    public Totals Totals { get; private set; } = new(0, 0, 0, 0, 0);
    public string? OrderError { get; private set; }

    private bool Load()
    {
        Lines = _cart.Resolve();
        Totals = _pricing.Calculate(Lines);
        return Lines.Count > 0;
    }

    public IActionResult OnGet() => Load() ? Page() : RedirectToPage("/Cart/Index");

    public IActionResult OnPost()
    {
        if (!Load()) return RedirectToPage("/Cart/Index");
        if (!ModelState.IsValid) return Page();

        var order = _orders.Place(new CheckoutRequest
        {
            Email = Input.Email.Trim(), FullName = Input.FullName.Trim(), Phone = Input.Phone,
            Address = Input.Address.Trim(), City = Input.City.Trim(), State = Input.State.Trim(),
            Pin = Input.Pin, PaymentMethod = Input.PaymentMethod
        }, Lines, out var error);

        if (order is null)
        {
            OrderError = error ?? "We couldn't place your order. Please review your bag and try again.";
            Load();
            return Page();
        }

        _cart.Clear();
        HttpContext.Session.SetString("aurel.lastOrder", order.Id);
        return RedirectToPage("Confirmation", new { id = order.Id });
    }
}
