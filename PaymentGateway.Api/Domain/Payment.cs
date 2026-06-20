namespace PaymentGateway.Api.Domain;

public class Payment
{
  public Guid Id { get; }
  public int Amount { get; }
  public string Currency { get; }
  public CardDetails CardDetails { get; }
  public PaymentStatus? PaymentStatus { get; private set; }
  public string? AuthorizationCode { get; private set; }
  
  public Payment(Guid id, int amount, string currency, CardDetails cardDetails)
  {
    Id = id;
    Amount = amount;
    Currency = currency;
    CardDetails = cardDetails;
  }
  
  public void AcceptPayment(string authorizationCode)
  {
    ArgumentNullException.ThrowIfNull(authorizationCode);
    EnsurePaymentCanBeUpdated();

    PaymentStatus = Domain.PaymentStatus.Authorized;
    AuthorizationCode = authorizationCode;
  }

  public void DeclinePayment()
  {
    EnsurePaymentCanBeUpdated();
    PaymentStatus = Domain.PaymentStatus.Declined;
  }
  
  public void RejectPayment()
  {
    EnsurePaymentCanBeUpdated();
    PaymentStatus = Domain.PaymentStatus.Rejected;
  }

  private void EnsurePaymentCanBeUpdated()
  {
    if (PaymentStatus.HasValue)
    {
      throw new InvalidOperationException("Payment has already been processed.");
    }
  }
}