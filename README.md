# ChuA Sample API

Small public-safe API project that demonstrates practical backend organization, validation, services, persistence abstraction, logging, health checks, documentation, and automated checks.

The sample domain is generic work-item tracking. It is not copied from any private system and does not expose proprietary implementation details, customer data, credentials, tenant values, or internal URLs.

## What It Shows

- Minimal API endpoints
- DTOs and request validation
- Application service layer
- Domain model separated from HTTP and persistence
- Repository abstraction with in-memory persistence
- Structured logging through built-in ASP.NET Core logging
- Health endpoint
- Centralized error handling
- Basic automated checks with no third-party test package dependency

## Repository Structure

```text
src/
  ChuA.SampleApi.Api/
  ChuA.SampleApi.Application/
  ChuA.SampleApi.Domain/
  ChuA.SampleApi.Infrastructure/
tests/
  ChuA.SampleApi.Tests/
docs/
  api.md
  testing.md
```

## Run

```powershell
dotnet run --project src\ChuA.SampleApi.Api\ChuA.SampleApi.Api.csproj
```

## Endpoints

```text
GET  /health
GET  /api/work-items
GET  /api/work-items/{id}
POST /api/work-items
POST /api/work-items/{id}/complete
```

Example create request:

```json
{
  "title": "Review API contract",
  "description": "Check DTOs, validation, and response shape."
}
```

## Test

```powershell
dotnet run --project tests\ChuA.SampleApi.Tests\ChuA.SampleApi.Tests.csproj
```

## Roadmap

- Add optional SQLite implementation
- Add OpenAPI examples
- Add pagination and filtering
- Add container build example

## License

This repository is proprietary and source-available only when shared by the copyright holder. See [LICENSE.txt](LICENSE.txt) for full license information.
