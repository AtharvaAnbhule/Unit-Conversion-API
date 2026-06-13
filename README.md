# UnitConversion API

A production-ready ASP.NET Core 8 Web API for converting values between supported units across length, weight, and temperature. The solution follows Clean Architecture, the Strategy Pattern, the Factory Pattern, Dependency Injection, FluentValidation, Serilog, Swagger/OpenAPI, and xUnit tests.

## Project Overview

This repository provides a RESTful API to convert values between units such as meters to feet, pounds to kilograms, and Celsius to Fahrenheit. It is designed for future extension to hundreds of units and categories with minimal code changes.

## Features

- POST /api/conversions
- GET /health
- OpenAPI/Swagger documentation
- Serilog request and exception logging
- FluentValidation for request validation
- Strategy + Factory-based conversion engine
- Docker support and GitHub Actions CI

## Architecture

The solution is split into four layers:

- Domain: entities, enums, interfaces, exceptions, value objects
- Application: DTOs, contracts, validators, services
- Infrastructure: unit registry, strategies, factory, conversion engine
- API: controllers, middleware, DI wiring, Swagger, logging

## Design Patterns Used

- Strategy Pattern: dedicated conversion strategies per category
- Factory Pattern: automatic strategy resolution by category
- Dependency Injection: all services and strategies are registered in DI containers

## Running Locally

From the repository root:

1. dotnet restore
2. dotnet build UnitConversion.sln
3. dotnet run --project src/UnitConversion.API/UnitConversion.API.csproj

The API will start on the configured launch URL from the project profile, which is currently http://localhost:5257.

To verify it is running:

- Open http://localhost:5257/health
- Or use Swagger at http://localhost:5257/swagger

### Test the conversion endpoint

Use this request body in Postman, curl, or Swagger:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

Expected response:

```json
{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.084,
  "category": "Length"
}
```

You can also test the health check endpoint:

```http
GET http://localhost:5257/health
```

Expected health response:

```json
{
  "status": "Healthy"
}
```

## Running with Docker

From the repository root:

1. docker compose up --build

Then open:

- http://localhost:8080/health
- http://localhost:8080/swagger

### Docker test body

Send this POST request to http://localhost:8080/api/conversions:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

Expected response:

```json
{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.084,
  "category": "Length"
}
```

## Testing

Run the full solution tests from the repository root:

```bash
dotnet test UnitConversion.sln
```

## API Usage Examples

Request:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

Response:

```json
{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.084,
  "category": "Length"
}
```

## Testing

Run the full suite with:

```bash
dotnet test UnitConversion.sln
```

## Design Decisions

The Strategy Pattern keeps conversion logic isolated and easy to extend, while the Factory Pattern centralizes category-to-strategy resolution. This enables new unit families and new categories to be added without touching controllers or the main service path.

## Scalability

The registry-driven design supports:

- Hundreds of units without rewriting business logic
- Database-backed unit definitions in the future
- Admin tooling and dynamic unit management
- Caching and distributed deployment as scale needs grow

## Assumptions

- All conversions use the metric base units for length and weight.
- Temperature conversions use standard Celsius/Fahrenheit/Kelvin formulas.
- The API focuses on core conversion scenarios and is ready for future extension.
