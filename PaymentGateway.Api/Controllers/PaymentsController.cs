using Microsoft.AspNetCore.Mvc;
using PaymentGateway.Api.Infrastructure.Persistence;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PaymentsController : ControllerBase
{
  private readonly IDbContext _ctx;
  private readonly ILogger<PaymentsController> _logger;
  private readonly IPaymentService _service;

  public PaymentsController(IDbContext ctx, IPaymentService service, ILogger<PaymentsController> logger)
  {
    _ctx = ctx;
    _service = service;
    _logger = logger;
  }
  
  [HttpGet("{id:guid}", Name = "GetPayment")]
  [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Get(Guid id)
  {
    var payment = await _ctx.GetPayment(id);
    if (payment is null)
    {
      return NotFound();
    }
    
    return Ok(PaymentResponse.FromPayment(payment));
  }
  
  [HttpPost()]
  [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status502BadGateway)]
  public async Task<IActionResult> Process([FromBody] PaymentRequest request)
  {
    var result = await _service.ProcessPayment(new Domain.Payment(
      Guid.NewGuid(), 
      request.Amount, 
      request.Currency, 
      new Domain.CardDetails(request.CardNumber, request.Cvv, request.ExpiryMonth, request.ExpiryYear)
    ));

    return result.Match<IActionResult>(
      payment => CreatedAtRoute(
        routeName: "GetPayment",
        routeValues: new {
          id = payment.Id
        },
        value: PaymentResponse.FromPayment(payment)
      ),
      statusCode => StatusCode(statusCode)
    );
  }
}