using PaymentGateway.Api.Models;
using System.Net.Http.Json;

namespace PaymentGateway.Api.Tests.PaymentControllerTests;

[TestFixture]
public class When_an_invalid_payment_request_is_sent
{
  private static IEnumerable<PaymentRequest> InvalidPaymentRequests
  {
    get
    {
      // Invalid amount 1
      yield return new PaymentRequest() {
        Amount = -100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid amount 2
      yield return new PaymentRequest() {
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid currency 1
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "US",
        CardNumber = "4343137551139347",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid currency 2
      yield return new PaymentRequest() {
        Amount = 100,
        CardNumber = "4343137551139347",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid card number 1
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid card number 2
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "43434343434343434343",
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid card number 3
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = null!,
        Cvv = "822",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid CVV 1
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = "82245",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid CVV 2
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = "82",
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid CVV 3
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = null!,
        ExpiryMonth = 12,
        ExpiryYear = 2026
      };
      // Invalid Expiry month 1
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = null!,
        ExpiryYear = 2026
      };
      // Invalid Expiry month 2
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = null!,
        ExpiryMonth = 13,
        ExpiryYear = 2026
      };
      // Invalid Expiry year 1
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = null!,
        ExpiryMonth = 13,
        ExpiryYear = 2020
      };
      // Invalid Expiry year 2
      yield return new PaymentRequest() {
        Amount = 100,
        Currency = "USD",
        CardNumber = "4343137551139347",
        Cvv = null!,
        ExpiryMonth = 13,
      };
    }
  }

  private PaymentsApiFactory _factory = null!;
  private HttpClient _client = null!;

  [SetUp]
  public void SetUp()
  {
    _factory = new PaymentsApiFactory();
    _client = _factory.CreateClient();
  }

  [TearDown]
  public void TearDown()
  {
    _client.Dispose();
    _factory.Dispose();
  }

  [Test]
  [TestCaseSource(nameof(InvalidPaymentRequests))]
  public async Task The_request_fails_with_400_response(PaymentRequest request)
  {
    var response = await _client.PostAsJsonAsync("/payments/", request);
    Assert.That((int) response.StatusCode, Is.EqualTo(400));
  }
}