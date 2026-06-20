using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Infrastructure.Integrations;

public class BankResponse
{
  public bool Authorized { get; set; }
  
  [JsonPropertyName("authorization_code")]
  public string? AuthorizationCode { get; set; }
}
