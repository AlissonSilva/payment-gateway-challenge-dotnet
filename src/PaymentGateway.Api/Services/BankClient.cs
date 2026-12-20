using System.Net;
using System.Net.Http.Json;

using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services;

public sealed class BankClient(HttpClient httpClient) : IBankClient
{
    public async Task<BankPaymentResult> ProcessAsync(
        PostPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var bankRequest = new
        {
            card_number = request.EffectiveCardNumber,
            expiry_date = $"{request.ExpiryMonth:00}/{request.ExpiryYear}",
            currency = request.Currency!.ToUpperInvariant(),
            amount = request.Amount,
            cvv = request.EffectiveCvv
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/payments",
            bankRequest,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
            return new BankPaymentResult(false, true);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"The acquiring bank returned {(int)response.StatusCode}.",
                null,
                response.StatusCode);

        var bankResponse = await response.Content.ReadFromJsonAsync<BankResponse>(
            cancellationToken: cancellationToken);

        return new BankPaymentResult(bankResponse?.Authorized == true, false);
    }

    private sealed record BankResponse(bool Authorized);
}
