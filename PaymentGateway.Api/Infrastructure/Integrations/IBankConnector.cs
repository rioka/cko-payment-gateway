using PaymentGateway.Api.Domain;

namespace PaymentGateway.Api.Infrastructure.Integrations;

/// <summary>
/// Contract for the bank connector, which is responsible for communicating with the bank's API to authorize payments.
/// </summary>
public interface IBankConnector
{
  Task<Result<BankResponse>> AuthorizePayment(Payment payment);
}