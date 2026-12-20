using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services;

public interface IPaymentsRepository
{
    void Add(PostPaymentResponse payment);
    PostPaymentResponse? Get(Guid id);
}

public sealed class PaymentsRepository : IPaymentsRepository
{
    private readonly object _lock = new();
    private readonly List<PostPaymentResponse> _payments = [];

    public IReadOnlyCollection<PostPaymentResponse> Payments
    {
        get
        {
            lock (_lock)
                return _payments.ToArray();
        }
    }

    public void Add(PostPaymentResponse payment)
    {
        lock (_lock)
            _payments.Add(payment);
    }

    public PostPaymentResponse? Get(Guid id)
    {
        lock (_lock)
            return _payments.FirstOrDefault(p => p.Id == id);
    }
}