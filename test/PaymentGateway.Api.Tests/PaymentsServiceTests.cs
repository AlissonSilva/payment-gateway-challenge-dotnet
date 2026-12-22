using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public sealed class PaymentsServiceTests
{
    [Fact]
    public async Task StoresAuthorizedPaymentWithMaskedCardNumber()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentsService(new FakeBankClient(true), repository);
        var request = ValidRequest();

        var payment = await service.ProcessAsync(request, CancellationToken.None);

        Assert.Equal(PaymentStatus.Authorized, payment.Status);
        Assert.Equal(1111, payment.CardNumberLastFour);
        Assert.Same(payment, repository.Get(payment.Id));
    }

    [Fact]
    public async Task StoresDeclinedPayment()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentsService(new FakeBankClient(false), repository);

        var payment = await service.ProcessAsync(ValidRequest(), CancellationToken.None);

        Assert.Equal(PaymentStatus.Declined, payment.Status);
    }

    [Fact]
    public async Task ThrowsWhenBankIsUnavailable()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentsService(new FakeBankClient(false, true), repository);

        await Assert.ThrowsAsync<BankUnavailableException>(
            () => service.ProcessAsync(ValidRequest(), CancellationToken.None));
    }

    private static PostPaymentRequest ValidRequest()
    {
        return new PostPaymentRequest
        {
            CardNumber = "2222405343241111",
            ExpiryMonth = 12,
            ExpiryYear = 2030,
            Currency = "GBP",
            Amount = 1050,
            CvvText = "123"
        };
    }

    private sealed class FakeBankClient(bool authorized, bool unavailable = false) : IBankClient
    {
        public Task<BankPaymentResult> ProcessAsync(
            PostPaymentRequest request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new BankPaymentResult(authorized, unavailable));
        }
    }
}
