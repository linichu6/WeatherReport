# Contributing Guidelines

## Purpose
This file documents the architecture, coding standards, and contribution workflow for the WeatherReport solution. It helps maintain consistency across the codebase and provides examples to accelerate development.

## Architecture & Layers
The solution follows a layered, dependency-inverted architecture. Each layer has a single responsibility and depends only on abstractions where appropriate.

- `Contracts` (POCOs / DTOs)
  - Location for data transfer objects shared across layers: e.g., `WeatherResponse`, `WeatherForecast`, `IpLocationResponse`, `GeoResult`.
  - Should contain only simple properties and minimal logic.

- `Repositories`
  - Responsible for external I/O: HTTP calls, database access, or third-party API clients.
  - Expose interfaces (e.g., `IWeatherRepository`) in this project or a shared contracts project.
  - Methods must be `async` and return `Task<T?>` when the result may be null.

- `Providers` (Business Logic)
  - Implement application logic and coordinate calls to repositories.
  - Expose interfaces (e.g., `IWeatherProvider`) that API controllers or other consumers depend on.
  - Keep providers thin; orchestration and error handling belong here.

- `API` (ASP.NET Core)
  - Exposes HTTP endpoints and depends on provider interfaces.
  - Responsible for input validation, minimal adaptations, and returning appropriate HTTP statuses.

- `Tests`
  - Unit tests for providers, repositories (where possible with mocks), and integration tests for API.
  - Use `xUnit` for unit tests and `Moq` for mocking dependencies.

## Project / Folder Layout

- `WeatherReport/Contracts` - DTOs and response models
- `WeatherReport/Repositories` - Repository interfaces and implementations
- `WeatherReport/Providers` - Business logic and provider implementations
- `WeatherReport.Api` - (optional) ASP.NET Core Web API project with controllers and DI registration
- `WeatherReportTests` - Unit and integration tests

## Coding Standards & Guidelines

- Target frameworks: primarily `.NET 6` (lib projects) and `.NET 8` where applicable for new services.
- Language version: C# 10 (follow project settings).
- Naming:
  - Public interfaces use `I` prefix (e.g., `IWeatherRepository`, `IWeatherProvider`).
  - Public classes use PascalCase.
  - Private fields: `_camelCase` (leading underscore) for injected dependencies.
- Async:
  - All I/O methods must be `async` and return `Task<T>` or `Task`.
  - Prefer `ConfigureAwait(false)` in library code only when required; in ASP.NET Core it is not necessary.
- Nullability and guard clauses:
  - Be explicit about nullable reference types where appropriate.
  - Throw meaningful exceptions from providers when a required resource is missing.
- Exceptions:
  - Providers may throw domain-specific exceptions or `InvalidOperationException`/`ArgumentException` with clear messages. Controllers should translate these to appropriate HTTP responses.
- Dependencies:
  - Use constructor injection for all dependencies.
  - Keep dependency graphs minimal and inject interfaces, not concrete classes.

## Tests

- Use `xUnit` as the test framework and `Moq` for mocks.
- Keep tests fast and deterministic.
- Unit tests should only test one unit and mock external dependencies.
- Example unit test structure:
  - Arrange: create mocks and set expectations
  - Act: call the method under test
  - Assert: verify outputs and interactions

## Running the Solution

- Restore packages: `dotnet restore` at the solution root.
- Build: `dotnet build`.
- Run tests: `dotnet test`.
- If an API project exists, run it via `dotnet run --project WeatherReport.Api`.

## Example: API Controller Function

This example shows a minimal ASP.NET Core controller that uses `IWeatherProvider` to expose a `GET /weather/current` endpoint which accepts an optional `ip` query parameter.

```csharp WeatherReport.Api/Controllers/WeatherController.cs
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WeatherReport.Contracts;
using WeatherReport.Providers;

namespace WeatherReport.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherProvider _weatherProvider;

        public WeatherController(IWeatherProvider weatherProvider)
        {
            _weatherProvider = weatherProvider;
        }

        // GET api/weather/current?ip=1.2.3.4
        [HttpGet("current")]
        public async Task<ActionResult<WeatherResponse>> GetCurrent([FromQuery] string? ip)
        {
            // If ip is not provided, use REMOTE_ADDR or other fallback defined by the provider or middleware
            if (string.IsNullOrWhiteSpace(ip))
            {
                return BadRequest("Query parameter 'ip' is required.");
            }

            WeatherResponse result;

            try
            {
                result = await _weatherProvider.GetCurrentLocationWeatherAsync(ip);
            }
            catch (System.Exception ex)
            {
                // Translate domain exceptions to HTTP status codes as appropriate.
                return Problem(detail: ex.Message, statusCode: 500);
            }

            return Ok(result);
        }
    }
}
```

## Pull Request / Contribution Workflow

- Fork the repository and create a topic branch for your feature/bugfix.
- Keep PRs small and focused.
- Ensure all new code is covered by tests.
- Run `dotnet test` locally and ensure the solution builds.

## Contact / Questions

Open an issue if you need design clarifications before implementing larger changes.

---

These rules are intentionally pragmatic. If you need stricter rules (formatting, analyzers, stylecop, or editorconfig additions), we can add an `.editorconfig` and CI checks next.