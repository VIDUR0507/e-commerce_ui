using Aurel.Web.Models;

namespace Aurel.Web.Services;

public class CheckoutRequest
{
    public string Email { get; init; } = "";
    public string FullName { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Address { get; init; } = "";
    public string City { get; init; } = "";
    public string State { get; init; } = "";
    public string Pin { get; init; } = "";
    public string PaymentMethod { get; init; } = "UPI";
}

public class OrderService
{
    public static readonly string[] Statuses = { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };

    private readonly object _lock = new();
    private readonly List<Order> _orders = new();
    private int _next = 2049;
    private readonly CatalogService _catalog;
    private readonly PricingService _pricing;
    private readonly IPaymentGateway _gateway;

    public OrderService(CatalogService catalog, PricingService pricing, IPaymentGateway gateway)
    {
        _catalog = catalog;
        _pricing = pricing;
        _gateway = gateway;
        SeedSamples();
    }

    public IReadOnlyList<Order> All()
    {
        lock (_lock) return _orders.OrderByDescending(o => o.CreatedUtc).ToList();
    }

    public Order? Find(string id)
    {
        lock (_lock) return _orders.FirstOrDefault(o => o.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Revalidates stock and prices, reserves stock atomically and snapshots the order.</summary>
    public Order? Place(CheckoutRequest request, IReadOnlyList<CartLineView> lines, out string? error)
    {
        error = null;
        if (lines.Count == 0) { error = "Your bag is empty."; return null; }
        if (!_catalog.TryReserve(lines.Select(l => (l.Product.Slug, l.Qty)), out error)) return null;

        var totals = _pricing.Calculate(lines);
        string id;
        lock (_lock) id = $"AU-{_next++}";
        var payment = _gateway.CreateSession(id, totals.Total, request.PaymentMethod);

        var order = new Order
        {
            Id = id,
            CreatedUtc = DateTime.UtcNow,
            Email = request.Email, FullName = request.FullName, Phone = request.Phone,
            Address = request.Address, City = request.City, State = request.State, Pin = request.Pin,
            PaymentMethod = request.PaymentMethod,
            PaymentReference = payment.Reference,
            PaymentStatus = payment.Status,
            Items = lines.Select(l => new OrderItem(l.Product.Sku, l.Product.Name, l.Finish, l.Product.Price, l.Qty)).ToList(),
            Subtotal = totals.Subtotal, Delivery = totals.Delivery, Discount = totals.Discount, Total = totals.Total
        };
        lock (_lock) _orders.Add(order);
        return order;
    }

    public bool SetStatus(string id, string status)
    {
        if (!Statuses.Contains(status)) return false;
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null) return false;
            if (order.Status == "Cancelled") return false;
            if (status == "Cancelled" && !order.IsSample)
                foreach (var item in order.Items) _catalog.Restock(item.Sku, item.Qty);
            order.Status = status;
            return true;
        }
    }

    private void SeedSamples()
    {
        void Add(int n, string name, string email, string status, string sku, string product, string finish, decimal price, int daysAgo)
        {
            _orders.Add(new Order
            {
                Id = $"AU-{n}", CreatedUtc = DateTime.UtcNow.AddDays(-daysAgo).AddHours(-n % 5),
                FullName = name, Email = email, Phone = "9000000000", Address = "Sample address", City = "Lucknow", State = "Uttar Pradesh", Pin = "226001",
                PaymentMethod = "UPI", PaymentReference = $"SAMPLE-{n}", PaymentStatus = "Paid (sample)", Status = status, IsSample = true,
                Items = { new OrderItem(sku, product, finish, price, 1) },
                Subtotal = price, Total = price
            });
        }
        Add(2048, "Riya Mehta", "riya@example.com", "Processing", "AU-AUD-S1", "Studio One", "Champagne", 12990, 0);
        Add(2047, "Arjun Rao", "arjun@example.com", "Shipped", "AU-WER-T2", "Time / 02", "Graphite", 18500, 1);
        Add(2046, "Sara Khan", "sara@example.com", "Delivered", "AU-AUD-MN", "Aurel Mini", "Graphite", 6490, 2);
        Add(2045, "Kabir Verma", "kabir@example.com", "Delivered", "AU-AUD-SP", "Studio Pro", "Silver", 21990, 3);
        Add(2044, "Meera Iyer", "meera@example.com", "Delivered", "AU-AUD-S1", "Studio One", "Silver", 12990, 5);
    }
}
