using PaymentGateway.Api.Domain;
using PaymentGateway.Api.Models;
using System.Net.Http.Json;

namespace PaymentGateway.Api.Tests.PaymentControllerTests;

[TestFixture]
public class When_retrieving_a_payment
{
  // A fixed Guid that will be seeded into the store before each test
  private static readonly Guid _100_USD_PaymentId = Guid.Parse("454DAEC6-B7FB-4DA3-961E-5F2CC8E9E615");
  private static readonly Guid _100_GBP_PaymentId = Guid.Parse("A1B2C3D4-E5F6-7890-1234-56789ABCDEF0");

  private static IEnumerable<Guid> GetPaymentScenarios {
    get {
      yield return _100_USD_PaymentId;
      yield return _100_GBP_PaymentId;
    }
  }
  
  private PaymentsApiFactory _factory = null!;
  private HttpClient _client = null!;

  [SetUp]
  public void SetUp()
  {
    var seed = new[] {
      new Payment(_100_USD_PaymentId, 10_000, "USD", new CardDetails("4343137551139347", "822", 12, 2026)),
      new Payment(_100_GBP_PaymentId, 10_000, "GBP", new CardDetails("4134613481337206", "464", 8, 2029))
    };

    _factory = new PaymentsApiFactory(seed);
    _client = _factory.CreateClient();
  }

  [TearDown]
  public void TearDown()
  {
    _client.Dispose();
    _factory.Dispose();
  }

  [Test]
  [TestCaseSource(nameof(GetPaymentScenarios))]
  public async Task An_existing_payment_is_found(Guid id)
  {
    var response = await _client.GetAsync($"/payments/{id}");

    Assert.That((int) response.StatusCode, Is.EqualTo(200));
    var payment = await response.Content.ReadFromJsonAsync<PaymentResponse>();
    Assert.That(payment, Is.Not.Null);
    Assert.That(payment.Id, Is.EqualTo(id));
  }

  [Test]
  public async Task Non_existing_payment_returns_404()
  {
    var response = await _client.GetAsync($"/payments/{Guid.NewGuid()}");

    Assert.That((int) response.StatusCode, Is.EqualTo(404));
  }
}