using PaymentGateway.Api.Infrastructure.Integrations;
using System.Net;
using System.Net.Http.Json;

namespace PaymentGateway.Api.Tests.Internals;

/// <summary>
/// <para>
/// A <see cref="DelegatingHandler"/> to avoid dependencies on external services
/// </para>
/// <para>
/// Mocked responses are based on the last digit of the card number in the request payload:
/// - 1, 3, 5, 7: authorized
/// - 2, 4, 6, 8: declined
/// - 0: service unavailable, i.e. 503  
/// - 9: bad request, i.e. 404
/// </para>
/// </summary>
internal class FakeHandler : DelegatingHandler
{
  protected override async Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request,
    CancellationToken cancellationToken)
  {
    var payload = await request.Content!.ReadFromJsonAsync<PaymentRequest>(cancellationToken);
    var lastDigit = payload?.CardNumber.LastOrDefault();

    return lastDigit switch {
      '1' or '3' or '5' or '7' => Authorized(),
      '2' or '4' or '6' or '8' => Declined(),
      '0' => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
      '9' => new HttpResponseMessage(HttpStatusCode.BadRequest)
    };
  }

  private static HttpResponseMessage Authorized() => JsonResponse(HttpStatusCode.OK,
    new { authorized = true, authorization_code = Guid.NewGuid().ToString() });

  private static HttpResponseMessage Declined() => JsonResponse(HttpStatusCode.OK,
    new { authorized = false, authorization_code = (string?) null });

  private static HttpResponseMessage JsonResponse<T>(HttpStatusCode status, T body) =>
    new HttpResponseMessage(status) { Content = JsonContent.Create(body) };
}