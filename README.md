# Checkout Challenge / Payment Gateway

This project is a simple payment gateway API that allows processing of payment requests. It includes a fake handler for testing purposes, simulating different payment outcomes based on the last digit of the credit card number.

## Deployment

- **docker-compose:**
  - Run `docker-compose up` to start the services.
  - The API will be available at `https://localhost:7095`.
  - The bank simulator will be available at `http://localhost:8080`.

- **Sample POST request returning `Authorized` status**:
  ```json
  {
    "cardNumber": "4343137551139347",
    "expiryMonth": 12,
    "expiryYear": 2026,
    "currency": "GBP",
    "amount": 100,
    "cvv": "822"
  }

## Project Overview

The service is implemented as a single project, `PaymentGateway.Api`: it is structured in a way that allows for easy separation into multiple projects if needed. 

> A more modular architecture would likely be adopted in a production environment, with separate projects for API, services, infrastructure, and domain layers.

The main components are:

- **Controllers** - Handles HTTP requests and interacts with the service layer.
- **Models** - Defines HTTP requests with data annotations for validation.
- **Domain** - Defines domain classes (`Payment`).
- **Services** - Contains business logic for processing payments.
- **Infrastructure** - Handles communication with the bank and database.

> I considered using the Mediator pattern for better separation of concerns, but opted for a simpler approach due to the project's scope. In a production environment, I would likely implement the Mediator pattern to decouple the controller from the service layer.
> 
> This is somehow evident in the `PaymentController`, where the controller directly calls the service layer when authorizing a payment, but uses the repository layer when retrieving a payment by its ID: this is a trade-off made for simplicity in this demonstration project but, when switching to something like MediatR, the current `PaymentService` would be redundant, as that logic would be implemented in the handler itself.

There's also a `PaymentGateway.Tests` project that contains e2e tests for the API endpoints; I've decided to write test directly against the API endpoints to ensure that the entire flow is tested, including the controller, service, and repository layers. This approach provides a more comprehensive validation of the system's behavior.

In more complex scenarios, I would consider adding unit tests for relevant components, to ensure that each component behaves as expected in isolation. However, for this demonstration project, I focused on end-to-end testing to validate the overall functionality of the payment gateway.

## Design Decisions and Limitations

> This solution adopted centralized package management, with the `Directory.Packages.props` file defining the versions of all dependencies. This approach ensures consistency across the solution and simplifies dependency management.

**Authentication & Authorization** 

No authentication has been added, to stay within the suggested time constraint. As a consequence, payments are not scoped per merchant. I think this is acceptable for this demonstration project, but in a production environment, OAuth with client-credentials grant should be used to secure the API.

**Idempotency**

I initially planned to support idempotency keys, but then I noticed that the bank simulator does not support them. As a result, I did not implement retry logic, as it could lead to duplicate payments, but I certainly would consider introducing a package like [Polly](https://www.pollydocs.org/) for handling retries in a more controlled manner.

**Stronger consistency guarantees**

Currently, the system does not provide strong consistency guarantees, e.g., if an exception is thrown after the payment has been processed by the bank but before the payment is recorded in the database, the system may end up in an inconsistent state. In a real-world scenario, I would consider implementing a state machine: in this case, a background process periodically tries to reconcile the state of the payments in the database with the state of the payments in the bank, to ensure that the system remains consistent.

**Payment Rejected**

If the bank rejects a request (i.e., status code `400` is returned), no payment is created, and the status code `400` is returned to the client. 

**Request to bank fails**

If the request to the bank fails (i.e., status code `503` is returned), no payment is created, and the status code is returned to the client: I think this is the best option in this context, because other status code would mislead the caller.

**Unexpected exceptions**

When a request to the bank results in an unexpected exception, I decide to return a `502` status code to the client: I think this is the best option in this context, because other status code would mislead the caller, while `502` clearly indicates that the error is somewhere else, and out of our direct control.

**Logging**

No advanced logging has been implemented, but I would consider using a structured logging library like Serilog in a production environment, to provide better insights into the system's behavior and facilitate troubleshooting.

**Telemetry**

No telemetry has been implemented, but I would consider using a telemetry library like OpenTelemetry in a production environment, to collect and analyze metrics, traces, and logs for better observability and performance monitoring.