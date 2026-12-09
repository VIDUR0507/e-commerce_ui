using Aurel.Web.Models;

namespace Aurel.Web.Services;

/// <summary>All totals are computed on the server from catalogue prices, never from posted values.</summary>
public class PricingService
{
    private readonly decimal _freeThreshold;
    private readonly decimal _fee;

    public PricingService(IConfiguration config)
    {
        _freeThreshold = config.GetValue("Store:FreeDeliveryThreshold", 2500m);
        _fee = config.GetValue("Store:DeliveryFee", 149m);
    }

    public Totals Calculate(IReadOnlyCollection<CartLineView> lines)
    {
        var subtotal = lines.Sum(l => l.LineTotal);
        var discount = 0m; // hook for coupons
        var delivery = subtotal == 0 || subtotal - discount >= _freeThreshold ? 0 : _fee;
        var remaining = subtotal == 0 ? 0 : Math.Max(0, _freeThreshold - (subtotal - discount));
        return new Totals(subtotal, delivery, discount, subtotal - discount + delivery, remaining);
    }
}
