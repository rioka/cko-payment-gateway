using PaymentGateway.Api.Domain;

namespace PaymentGateway.Api.Infrastructure.Persistence;

public interface IDbContext
{
  Task<Payment?> GetPayment(Guid paymentId);
  Task<Payment> AddPayment(Payment payment);
}
