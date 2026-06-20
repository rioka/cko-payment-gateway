using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using PaymentGateway.Api.Domain;
using PaymentGateway.Api.Infrastructure.Integrations;
using PaymentGateway.Api.Infrastructure.Persistence;
using PaymentGateway.Api.Tests.Internals;

namespace PaymentGateway.Api.Tests;

public class PaymentsApiFactory : WebApplicationFactory<Program>
{
  private readonly IEnumerable<Payment> _seed;

  /// <param name="seed">
  /// Payments to pre-populate the in-memory store with.
  /// Pass an empty collection (or omit) for a clean store.
  /// </param>
  public PaymentsApiFactory(IEnumerable<Payment>? seed = null)
  {
    _seed = seed ?? [];
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.ConfigureServices(services => {
      // Replace the real IDbContext with the test fake
      var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDbContext));
      if (descriptor is not null)
      {
        services.Remove(descriptor);
      }
      services.AddScoped<IDbContext>(_ => new FakeDbContext(_seed));

      // Replace the real bank HTTP client with the fake handler
      services
        .AddHttpClient<IBankConnector, BankConnector>()
        .AddHttpMessageHandler<FakeHandler>();
      services.AddTransient<FakeHandler>();
    });
  }
}