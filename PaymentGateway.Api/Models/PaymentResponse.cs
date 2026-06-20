namespace PaymentGateway.Api.Models;

#pragma warning disable CS8618
public class PaymentResponse
{
  public Guid Id { get; set; }
  public string Status { get; set; }
  public string Last4DigitsCreditCard { get; set; }
  public int ExpiryMonth { get; set; }
  public int ExpiryYear { get; set; }
  public string Currency { get; set; }
  public int Amount { get; set; }
  
  internal static PaymentResponse FromPayment(Domain.Payment payment)
  {
    return new PaymentResponse() {
      Id = payment.Id,
      Status = payment.PaymentStatus?.ToString() ?? "Unknown",
      Last4DigitsCreditCard = payment.CardDetails.CardNumber.Substring(payment.CardDetails.CardNumber.Length - 4),
      ExpiryMonth = payment.CardDetails.ExpiryMonth,
      ExpiryYear = payment.CardDetails.ExpiryYear,
      Currency = payment.Currency,
      Amount = payment.Amount
    };
  }
}
#pragma warning restore CS8618