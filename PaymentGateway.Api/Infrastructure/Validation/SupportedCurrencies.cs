using System.ComponentModel.DataAnnotations;

namespace PaymentGateway.Api.Infrastructure.Validation;

/// <summary>
/// Custom validator for supported currencies.
/// This attribute can be applied to properties to ensure that the value is one of the specified supported currencies.
/// </summary>
public class SupportedCurrenciesAttribute : ValidationAttribute
{
  private readonly string[] _supportedCurrencies;

  public SupportedCurrenciesAttribute(string[] supportedCurrencies)
  {
    _supportedCurrencies = supportedCurrencies;
  }

  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    if (value == null 
        || !_supportedCurrencies.Contains(value.ToString()))
    {
      return new ValidationResult($"Currency must be one of the following: {string.Join(", ", _supportedCurrencies)}.");
    }

    return ValidationResult.Success;
  }
}