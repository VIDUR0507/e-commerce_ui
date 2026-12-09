namespace Aurel.Web.Models;

public record Finish(string Name, string Hex);

public class Product
{
    public int Id { get; init; }
    public string Slug { get; init; } = "";
    public string Sku { get; init; } = "";
    public string Name { get; init; } = "";
    public string Descriptor { get; init; } = "";
    public string Description { get; init; } = "";
    public string Category { get; init; } = "";
    /// <summary>Art style used by the placeholder product illustration: headphones, watch, speaker, device.</summary>
    public string Kind { get; init; } = "headphones";
    public decimal Price { get; init; }
    public int Stock { get; set; }
    public bool IsPreorder { get; init; }
    public bool Featured { get; init; }
    public List<Finish> Finishes { get; init; } = new();
    public List<string> Specs { get; init; } = new();
    /// <summary>Photo URLs discovered in wwwroot/images/products (slug-1.jpg, slug-2.jpg ...). Empty = vector placeholder art.</summary>
    public List<string> Images { get; set; } = new();

    public bool InStock => Stock > 0 && !IsPreorder;
    public bool Purchasable => IsPreorder || Stock > 0;
}

public record ArtModel(string Kind, string Hex, string Label = "");

public record MediaModel(Product Product, string? Hex = null, bool Eager = false, bool Alt = true);

public class CartLine
{
    public string Slug { get; set; } = "";
    public string Finish { get; set; } = "";
    public int Qty { get; set; }
}

public class CartLineView
{
    public required Product Product { get; init; }
    public required string Finish { get; init; }
    public required string FinishHex { get; init; }
    public int Qty { get; init; }
    public string? Issue { get; init; }
    public decimal LineTotal => Product.Price * Qty;
}

public record Totals(decimal Subtotal, decimal Delivery, decimal Discount, decimal Total, decimal FreeDeliveryRemaining);

public record OrderItem(string Sku, string Name, string Finish, decimal UnitPrice, int Qty)
{
    public decimal LineTotal => UnitPrice * Qty;
}

public class Order
{
    public string Id { get; init; } = "";
    public DateTime CreatedUtc { get; init; }
    public string Email { get; init; } = "";
    public string FullName { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Address { get; init; } = "";
    public string City { get; init; } = "";
    public string State { get; init; } = "";
    public string Pin { get; init; } = "";
    public string PaymentMethod { get; init; } = "";
    public string PaymentReference { get; init; } = "";
    public string PaymentStatus { get; set; } = "Pending";
    public string Status { get; set; } = "Pending";
    public bool IsSample { get; init; }
    public List<OrderItem> Items { get; init; } = new();
    public decimal Subtotal { get; init; }
    public decimal Delivery { get; init; }
    public decimal Discount { get; init; }
    public decimal Total { get; init; }
}
