using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Infrastructure.Integrations;

internal class PaymentRequest
{
  [JsonPropertyName("card_number")]
  public required string CardNumber { get; set; }

  /// <summary>
  /// Card expiry date
  /// </summary>
  /// <remarks>Format: "MM/yyyy"</remarks>
  [JsonPropertyName("expiry_date")]
  public required string ExpiryDate { get; set; }

  [JsonPropertyName("currency")]
  public required string Currency { get; set; }

  [JsonPropertyName("amount")]
  public int Amount { get; set; }

  [JsonPropertyName("cvv")]
  public required string Cvv { get; set; }
}