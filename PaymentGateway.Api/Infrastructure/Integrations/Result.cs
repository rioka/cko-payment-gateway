namespace PaymentGateway.Api.Infrastructure.Integrations;

public class Result<T>
{
  public bool IsSuccess { get; private set; }
  public T? Value { get; }
  public string? Error { get; }

  public int? StatusCode { get; }

  private Result(bool success, T? value, string? error, int? statusCode = null)
  {
    if (success && error != null)
    {
      throw new InvalidOperationException("A successful result cannot have an error");
    }

    if (!success && value != null)
    {
      throw new InvalidOperationException("A failed result cannot have a value");
    }

    IsSuccess = success;
    Value = value;
    Error = error;
    StatusCode = statusCode;
  }

  public static Result<T> Success(T value) => new Result<T>(true, value, null);

  public static Result<T> Failure(string error, int? statusCode = null) => new Result<T>(false, default, error, statusCode);
}
