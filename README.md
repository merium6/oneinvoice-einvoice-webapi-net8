# OneInvoice e-Invoice Web API (Clean Architecture)

ASP.NET Core **.NET 8** Web API for an e-Invoice system, structured with **Clean Architecture**:

- **WebApi**: HTTP API + Swagger, auth pipeline, configuration loading
- **Application**: CQRS (MediatR) + validation + business use-cases
- **Domain**: entities/DTOs
- **Infrastructure**: EF Core (SQL Server), Identity, JWT provider, third-party integrations (LHDN)

## Repo name (unique suggestion)

Use this as your GitHub repository name:

- `oneinvoice-einvoice-webapi-net8`

## Quick start

### Requirements

- .NET SDK 8.x
- SQL Server (LocalDB/Express/Server)

### Configure (important)

This project loads required config files from `WebApi/Configurations/` (see `WebApi/Configurations/Startup.cs`).

Before running, update these files with **your real values**:

- `WebApi/Configurations/database.json` (SQL Server connection string)
- `WebApi/Configurations/jwt.json` (JWT secret/issuer/audience)
- `WebApi/Configurations/SMTP.json` (SMTP username/password)
- `WebApi/Configurations/EncryptionHelperKey.json` (encryption key/iv)

Note: secrets were replaced with placeholders to keep the repo safe for GitHub.

### Run API

From the repository root:

```bash
dotnet restore
dotnet run --project WebApi/WebApi.csproj
```

Swagger should open on:

- `http://localhost:5198/swagger`

## Solution structure

- `CleanArchitecture.sln`
- `Domain/`
- `Application/`
- `Infrastructure/`
- `WebApi/`

## Security notes

- Do **not** commit real passwords/keys.
- Prefer environment variables or a secret manager for production.

