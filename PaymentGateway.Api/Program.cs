using PaymentGateway.Api.Infrastructure.Integrations;
using PaymentGateway.Api.Infrastructure.Persistence;
using PaymentGateway.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services
  .AddHttpClient<IBankConnector, BankConnector>(c => {
    c.BaseAddress = new Uri(builder.Configuration["BankConnector:BaseUrl"]!);
  });

builder.Services
  .AddScoped<IDbContext, PaymentGatewayDbContext>()
  .AddScoped<IPaymentService, PaymentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Expose Program to the test project
public partial class Program { }
