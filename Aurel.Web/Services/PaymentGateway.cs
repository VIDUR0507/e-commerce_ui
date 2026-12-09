namespace Aurel.Web.Services;

public record PaymentSession(string Reference, string Status);

/// <summary>
/// Abstraction over the payment provider (Razorpay, Stripe, PayU...). Card data must never touch this server:
/// redirect to / embed the provider's hosted flow and treat signature-verified webhooks as authoritative.
/// </summary>
public interface IPaymentGateway
{
    PaymentSession CreateSession(string orderId, decimal amount, string method);
}

/// <summary>Placeholder gateway used until a merchant account is chosen. Marks payments as awaiting capture.</summary>
public class DemoPaymentGateway : IPaymentGateway
{
    public PaymentSession CreateSession(string orderId, decimal amount, string method) =>
        new($"DEMO-{orderId}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}", "Awaiting payment (demo gateway)");
}
