using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services;

public interface IBankClient
{
    Task<BankPaymentResult> ProcessAsync(PostPaymentRequest request, CancellationToken cancellationToken);
}

public sealed record BankPaymentResult(bool Authorized, bool Unavailable);
