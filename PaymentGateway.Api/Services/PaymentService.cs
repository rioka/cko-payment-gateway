using OneOf;
using PaymentGateway.Api.Domain;
using PaymentGateway.Api.Infrastructure.Integrations;
using PaymentGateway.Api.Infrastructure.Persistence;

namespace PaymentGateway.Api.Services;

public class PaymentService : IPaymentService
{
  private readonly IDbContext _ctx;
  private readonly IBankConnector _connector;
  private readonly ILogger<PaymentService> _logger;

  public PaymentService(IDbContext ctx, IBankConnector connector, ILogger<PaymentService> logger)
  {
    _ctx = ctx;
    _connector = connector;
    _logger = logger;
  }

  /// <inheritdoc/>
  public async Task<OneOf<Payment, int>> ProcessPayment(Payment payment)
  {
    var bankResult = await _connector.AuthorizePayment(payment);

    if (bankResult.IsSuccess)
    {
      if (bankResult.Value!.Authorized)
      {
        _logger.LogDebug("Payment {PaymentId} was authorized by the bank.", payment.Id);
        payment.AcceptPayment(bankResult.Value.AuthorizationCode!);
      }
      else
      {
        _logger.LogWarning("Payment {PaymentId} was declined by the bank.", payment.Id);
        payment.DeclinePayment();
      }

      await _ctx.AddPayment(payment);
      return payment;
    }

    // we may have a status code, or some unexpected exception have occurred
    // Payment is not saved
    _logger.LogError("Payment {PaymentId} failed with error: {ErrorMessage}", payment.Id, bankResult.Error);
    payment.RejectPayment();
    
    // Bad Gateway if no status code is provided
    return bankResult.StatusCode ?? StatusCodes.Status502BadGateway; 
  }
}