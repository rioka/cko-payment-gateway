using OneOf;
using PaymentGateway.Api.Domain;

namespace PaymentGateway.Api.Services;

public interface IPaymentService
{
  /// <summary>
  /// Sends a payment request to a bank
  /// </summary>
  /// <param name="payment">A payment</param>
  /// <returns>
  /// A tuple with either a <see cref="Payment"/> or an HTTP status code.
  /// <para>
  /// This tuple is filled as follows:
  /// - If the payment was processed by the bank (either authorized or declined), the payment is returned.
  /// - If the bank rejected the request, the status code returned by the bank is returned.
  /// - If an exception occurred, <see cref="StatusCodes.Status502BadGateway "/> is returned.
  /// </para>
  /// </returns>
  Task<OneOf<Payment, int>> ProcessPayment(Payment payment);
}