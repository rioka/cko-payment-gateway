using PaymentGateway.Api.Domain;
using System.Text.Json;

namespace PaymentGateway.Api.Infrastructure.Integrations;

public class BankConnector : IBankConnector
{
  private readonly HttpClient _client;
  private readonly ILogger<BankConnector> _logger;

  private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions() {
    PropertyNameCaseInsensitive = true
  };
  
  public BankConnector(HttpClient client, ILogger<BankConnector> logger)
  {
    _client = client;
    _logger = logger;
  }
  
  /// <summary>
  /// Request authorization for a <paramref name="payment"/> from the bank.
  /// </summary>
  /// <param name="payment">A payment</param>
  /// <returns>A result</returns>
  public async Task<Result<BankResponse>> AuthorizePayment(Payment payment)
  {
    var request = new PaymentRequest() {
      Amount = payment.Amount,
      Currency = payment.Currency,
      CardNumber = payment.CardDetails.CardNumber,
      Cvv = payment.CardDetails.Cvv,
      ExpiryDate = $"{payment.CardDetails.ExpiryMonth:00/payment.CardDetails.ExpiryYear:00}"
    };

    try
    {
      _logger.LogDebug("Sending payment authorization request to bank for payment {PaymentId}.", payment.Id);
      var response = await _client.PostAsJsonAsync("/payments", request, SerializerOptions);
      if (response.IsSuccessStatusCode)
      {
        var bankResponse = await response.Content.ReadFromJsonAsync<BankResponse>(SerializerOptions);

        return bankResponse == null
          ? Result<BankResponse>.Failure($"Failed to deserialize the bank response for payment {payment.Id}.", (int) response.StatusCode)
          : Result<BankResponse>.Success(bankResponse);
      }

      // 400 or any other error on the bank side
      _logger.LogDebug("Authorization request failed for payment {PaymentId} with status code {StatusCode}.", payment.Id, response.StatusCode);
      var responseContent = await response.Content.ReadAsStringAsync();
      return Result<BankResponse>.Failure(
        $"Authorization request failed for payment {payment.Id} with status code {response.StatusCode}: {responseContent}", 
        (int) response.StatusCode);
    }
    catch (Exception e)
    {
      _logger.LogError(e, e.Message);
      return Result<BankResponse>.Failure($"Unexpected bank error for payment {payment.Id}: {e.Message}");
    }
  }
}