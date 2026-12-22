using PaymentGateway.Api.Models;

namespace PaymentGateway.Api.Models.Responses;

/// <summary>Represents the outcome of a processed payment.</summary>
public sealed record PostPaymentResponse
{
    public Guid Id { get; init; }
    public PaymentStatus Status { get; init; }
    public int CardNumberLastFour { get; init; }
    public int ExpiryMonth { get; init; }
    public int ExpiryYear { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int Amount { get; init; }
}
