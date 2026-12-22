using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services;

public interface IPaymentsService
{
    Task<PostPaymentResponse> ProcessAsync(PostPaymentRequest request, CancellationToken cancellationToken);
    Task<PostPaymentResponse?> GetAsync(Guid id, CancellationToken cancellationToken);
}
