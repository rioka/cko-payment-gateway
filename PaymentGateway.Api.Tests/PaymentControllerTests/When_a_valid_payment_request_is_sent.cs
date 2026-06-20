using PaymentGateway.Api.Domain;
using PaymentGateway.Api.Models;
using System.Net.Http.Json;

namespace PaymentGateway.Api.Tests.PaymentControllerTests;

[TestFixture]
public class When_a_valid_payment_request_is_sent
{
  private PaymentsApiFactory _factory = null!;
  private HttpClient _client = null!;

  /// <summary>
  /// Scenarios for different payment requests and their expected outcomes.
  /// Each scenario includes:
  /// - a payload
  /// - the expected status code to be returned to the caller
  /// - the expected status of the payment, if the payment is actually processed by the bank 
  /// </summary>
  private static IEnumerable<object> PaymentRequests
  {
    get
    {
      // authorized
      yield return new object[] {
        new PaymentRequest() {
          Amount = 100,
          Currency = "USD",
          CardNumber = "4343137551139347",
          Cvv = "822",
          ExpiryMonth = 12,
          ExpiryYear = 2026
        },
        201,
        nameof(PaymentStatus.Authorized)
      };
      // declined
      yield return new object[] {
        new PaymentRequest() {
          Amount = 100,
          Currency = "USD",
          CardNumber = "4343137551139348",
          Cvv = "822",
          ExpiryMonth = 12,
          ExpiryYear = 2026
        },
        201,
        nameof(PaymentStatus.Declined)
      };
      // fail validation
      yield return new object[] {
        new PaymentRequest() {
          Amount = 100,
          Currency = "USD",
          CardNumber = "4343137551139349",
          Cvv = "822",
          ExpiryMonth = 12,
          ExpiryYear = 2026
        },
        400,
        (string) null!
      };
      // server error
      yield return new object[] {
        new PaymentRequest() {
          Amount = 100,
          Currency = "USD",
          CardNumber = "4343137551139340",
          Cvv = "822",
          ExpiryMonth = 12,
          ExpiryYear = 2026
        },
        503,
        (string) null!
      };
    }
  }
  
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
  [TestCaseSource(nameof(PaymentRequests))]
  public async Task It_is_processed_successfully(PaymentRequest request, int expectedHttpStatus, string? expectedStatus)
  {
    var response = await _client.PostAsJsonAsync("/payments/", request);

    Assert.That((int) response.StatusCode, Is.EqualTo(expectedHttpStatus));
    if (response.IsSuccessStatusCode)
    {
      var payment = await response.Content.ReadFromJsonAsync<PaymentResponse>();
      Assert.That(payment, Is.Not.Null);
      Assert.That(payment.Status, Is.EqualTo(expectedStatus));
    }
  }
}