# WeatherReport — Architecture & Instructions

Purpose
- Describe project layers, responsibilities, coding conventions and provide a ready-to-copy example of an API controller function.

Layers (single-responsibility, dependency-inverted)
- `Contracts`
  - DTOs / POCOs shared across layers (e.g., `WeatherResponse`, `WeatherForecast`, `IpLocationResponse`, `GeoResult`).
  - Keep simple properties, minimal logic.
- `Repositories`
  - External I/O: HTTP clients, DB access, third-party APIs.
  - Expose interfaces (e.g., `IWeatherRepository`) and `async` methods.
  - Methods that may return null: return `Task<T?>`.
- `Providers`
  - Business logic / orchestration. Implement provider interfaces (e.g., `IWeatherProvider`) and call repositories.
  - Keep providers thin and focused: error handling, retries, mapping.
- `Api` (`WeatherReport.Api`)
  - ASP.NET Core controllers only depend on provider interfaces.
  - Handle input validation, map domain results to HTTP responses.
- `Tests`
  - Unit tests for providers and repositories (use mocks).
  - Integration tests for API endpoints.
  - Use `xUnit` and `Moq`.

Coding & Project Rules
- Follow `.editorconfig` for formatting and naming.
- Prefer `async`/`await` and `Task<T?>` where null is possible.
- Keep classes single-purpose and expose behavior via interfaces.
- Unit-test provider behavior and error cases; mock `IWeatherRepository`/other dependencies.

Testing
- Test project must reference `xunit`, `xunit.runner.visualstudio`, and `Moq`.
- Use `Assert.ThrowsAsync<T>` to verify error paths.
- Keep test files well-formed with proper `using` directives and namespaces.

Error handling guidance
- Providers: throw domain-specific `Exception` (or better, custom exceptions) when a location can’t be resolved or data is missing.
- Controllers: translate provider exceptions to appropriate HTTP statuses:
  - Not found / invalid input -> `404` / `400`
  - Unexpected errors -> `500` with limited detail

DI registration (example)
- Register repository and provider implementations in `Program.cs`:
  - `builder.Services.AddScoped<IWeatherRepository, WeatherRepository>();`
  - `builder.Services.AddScoped<IWeatherProvider, WeatherProvider>();`

Minimal API controller example provided below; follow its pattern for other endpoints.