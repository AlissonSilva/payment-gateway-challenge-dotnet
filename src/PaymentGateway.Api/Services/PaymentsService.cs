using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services;

public sealed class PaymentsService(
    IBankClient bankClient,
    IPaymentsRepository paymentsRepository) : IPaymentsService
{
    public async Task<PostPaymentResponse> ProcessAsync(
        PostPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var bankResult = await bankClient.ProcessAsync(request, cancellationToken);
        if (bankResult.Unavailable)
            throw new BankUnavailableException();

        var cardNumber = request.EffectiveCardNumber;
        var payment = new PostPaymentResponse
        {
            Id = Guid.NewGuid(),
            Status = bankResult.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined,
            CardNumberLastFour = int.Parse(cardNumber[^4..]),
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            Currency = request.Currency!.ToUpperInvariant(),
            Amount = request.Amount
        };

        paymentsRepository.Add(payment);
        return payment;
    }

    public Task<PostPaymentResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(paymentsRepository.Get(id));
    }
}

public sealed class BankUnavailableException : Exception;
