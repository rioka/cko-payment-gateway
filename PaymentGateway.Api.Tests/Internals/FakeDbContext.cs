using PaymentGateway.Api.Domain;
using PaymentGateway.Api.Infrastructure.Persistence;
using System.Collections.Concurrent;

namespace PaymentGateway.Api.Tests.Internals;

/// <summary>
/// An instance-level, in-memory IDbContext used in tests.
/// Pre-seed it by passing Payment objects to the constructor.
/// </summary>
internal class FakeDbContext : IDbContext
{
  private readonly ConcurrentDictionary<Guid, Payment> _store;

  public FakeDbContext(IEnumerable<Payment>? seed = null)
  {
    _store = new ConcurrentDictionary<Guid, Payment>(
      (seed ?? []).ToDictionary(p => p.Id));
  }

  public Task<Payment?> GetPayment(Guid paymentId)
  {
    _store.TryGetValue(paymentId, out var payment);
    return Task.FromResult(payment);
  }

  public Task<Payment> AddPayment(Payment payment)
  {
    _store.TryAdd(payment.Id, payment);
    return Task.FromResult(payment);
  }
}