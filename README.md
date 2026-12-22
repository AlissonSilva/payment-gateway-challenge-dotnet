# Instructions for candidates

This is the .NET version of the Payment Gateway challenge. If you haven't already read this [README.md](https://github.com/cko-recruitment/) on the details of this exercise, please do so now. 

## Template structure
```
src/
    PaymentGateway.Api - a skeleton ASP.NET Core Web API
test/
    PaymentGateway.Api.Tests - an empty xUnit test project
imposters/ - contains the bank simulator configuration. Don't change this

.editorconfig - don't change this. It ensures a consistent set of rules for submissions when reformatting code
docker-compose.yml - configures the bank simulator
PaymentGateway.sln
```

Feel free to change the structure of the solution, use a different test library etc.

## API

- `POST /api/payments` validates and processes a payment through the bank simulator.
- `GET /api/payments/{id}` retrieves a previously processed payment.

Payments are kept in a thread-safe in-memory repository. The acquiring bank URL is
configured by `BankSimulator:BaseUrl` in `appsettings.json` and defaults to
`http://localhost:8080`.

Start the bank simulator with `docker-compose up`, then use `Payments.http`
from the repository root.

## Design considerations

- Full card numbers and CVVs are used only for the outbound bank request and are
  never stored or returned.
- Invalid requests are rejected locally with `400 Bad Request` and do not call
  the bank.
- A card whose number ends in an odd digit is authorized; an even digit is
  declined. A bank `503` response is exposed by the API as `502 Bad Gateway`.