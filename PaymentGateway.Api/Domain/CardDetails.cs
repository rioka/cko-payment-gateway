namespace PaymentGateway.Api.Domain;

public class CardDetails
{
  public string CardNumber { get; }
  public int ExpiryMonth { get; }
  public int ExpiryYear { get; }
  public string Cvv { get; }

  public CardDetails(string cardNumber, string cvv, int expiryMonth, int expiryYear)
  {
    CardNumber = cardNumber;
    Cvv = cvv;
    ExpiryMonth = expiryMonth;
    ExpiryYear = expiryYear;
  }
}