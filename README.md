# CardActionsService

ASP.NET Core Web API that determines which actions are available for a payment card based on its type, status, and PIN configuration.

## Technologies

- C#
- ASP.NET Core Web API (.NET 8)
- REST API
- HttpClient
- Docker
- Kestrel
- IIS Express
- xUnit
- In-memory sample data

## Features

- Retrieves card details by user ID and card number.
- Determines available card actions using configurable business rules.
- Supports case-insensitive user ID and card number lookup.
- Handles HTTP responses for successful requests, invalid input, and missing cards.
- Uses dedicated microservices for selected card actions.
- Includes unit tests for business rules, service logic, and controller behavior.

## Architecture

The application uses a hybrid approach to action processing. Some actions are handled by independent microservices, while the remaining actions are processed locally by the main application.

### Actions handled by microservices

The first three actions are handled by dedicated microservices:

| Action | Microservice | Hosting |
|---|---|---|
| ACTION1 | Action1Service | Kestrel |
| ACTION2 | Action2Service | IIS Express |
| ACTION3 | Action3Service | Docker |

The main `CardActionsService` communicates with these services over HTTP/HTTPS using `HttpClient`.

Each microservice maintains its own business rules and exposes endpoints for checking service availability, action availability, and retrieving action rules.

### Locally handled actions

Actions ACTION4–ACTION13 are handled directly by the main `CardActionsService`, using locally defined business rules in `CardActionRules`.

## API Endpoint

`GET /api/cards/{userId}/{cardNumber}`

### Responses

- `200 OK` — card found; returns the available actions.
- `400 Bad Request` — user ID or card number is empty or whitespace.
- `404 Not Found` — user or card does not exist.
- `500 Internal Server Error` — unexpected server error.

## Testing

The solution includes an xUnit test project covering card action rules, card lookup, service logic, and HTTP response handling.

## Data

The application currently uses in-memory sample data for card lookup and locally defined business rules. The card data source can be replaced with a database or an external service.

## Purpose

This project demonstrates REST API design, microservice architecture, inter-service communication, separation of responsibilities, business rule implementation, error handling, Docker containerization, and unit testing in .NET.

## Example Request

`GET /api/cards/User3/Card36`

## Example Response

```json
{
  "actions": [
    "ACTION3",
    "ACTION4",
    "ACTION9"
  ]
}
```