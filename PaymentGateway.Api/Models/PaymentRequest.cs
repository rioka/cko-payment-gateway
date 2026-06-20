using PaymentGateway.Api.Infrastructure.Validation;
using System.ComponentModel.DataAnnotations;

namespace PaymentGateway.Api.Models;

#pragma warning disable CS8618
public class PaymentRequest
{
  [Required]
  [RegularExpression(@"^\d{14,19}$", ErrorMessage = "Card number must not be null and must be between 14 and 19 digits.")]
  public string CardNumber { get; set; }
  
  [Range(1, 12, ErrorMessage = "Expiry month must be between 1 and 12.")]
  public int ExpiryMonth { get; set; }

  [Range(2026, 2100, ErrorMessage = "Expiry year must be between 2026 and 2100.")]
  public int ExpiryYear { get; set; }
  
  [Required]
  [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
  public string Cvv { get; set; }

  [Required]
  [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Currency must be a 3-letter ISO currency code.")]
  [SupportedCurrencies(["USD", "EUR", "GBP"])]
  public string Currency { get; set; }

  [Required]
  [Range(1, int.MaxValue, ErrorMessage = "Amount must be a positive integer.")]
  public int Amount { get; set; }
}
#pragma warning restore CS8618