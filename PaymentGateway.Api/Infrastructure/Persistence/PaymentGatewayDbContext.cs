using PaymentGateway.Api.Domain;
using System.Collections.Concurrent;

namespace PaymentGateway.Api.Infrastructure.Persistence;

public class PaymentGatewayDbContext : IDbContext
{
  private static readonly ConcurrentDictionary<Guid, Payment> PaymentStore = new();
  
  public Task<Payment?> GetPayment(Guid paymentId)
  {
    PaymentStore.TryGetValue(paymentId, out var payment); 
    return Task.FromResult(payment);
  }
  
  public Task<Payment> AddPayment(Payment payment)
  {
    PaymentStore.TryAdd(payment.Id, payment);
    
    return Task.FromResult(payment);
  }
}