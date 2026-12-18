# OCCTET

OCCTET is a multi-tenant **survey platform** focused on cyber-resilience / CRA (Cyber Resilience Act)
assessments. Organisations register, complete structured surveys, and receive scored results and
reports. The repository contains three parts:

| Component                            | Path                              | Stack                     |
| ------------------------------------ | --------------------------------- | ------------------------- |
| **Backend API**                      | `exp.Surveys.sln` (repo root)     | ASP.NET Core 8 Web API    |
| **Frontend SPA**                     | [`exp.Frontend/`](./exp.Frontend) | Vue 3 + Vite              |
| **Data onboarding tool** (one-off)   | `OnBoardingOcctetForNewVersion/`  | .NET console app          |

This README covers the **.NET backend**. See [`exp.Frontend/README.md`](./exp.Frontend/README.md)
for the frontend.

## Backend overview

The backend is an ASP.NET Core 8 Web API that exposes survey, organisation, reporting, and auth
endpoints. Content (survey copy, translations, breadcrumbs) is authored in the **Squidex** headless
CMS and fetched via GraphQL; survey structure and responses are stored in **PostgreSQL**. An AI
assistant streams answers to clients over **SignalR**.

### Tech stack

- **.NET 8** / ASP.NET Core Web API
- **PostgreSQL** via Entity Framework Core (Npgsql)
- **ASP.NET Identity** + **JWT** bearer authentication (with refresh tokens)
- **Azure Key Vault** for secrets and Data Protection key encryption
- **Squidex** headless CMS (GraphQL)
- **SignalR** for the streaming AI assistant
- **Serilog** (file logging), **AutoMapper**, **Swagger/Swashbuckle**
- **EPPlus** (Excel export), **MailKit/MimeKit** (email)

## Solution layout

The solution follows a strict, one-directional dependency chain:

```
exp.Backend         Web API host — controllers, SignalR hubs, auth, middleware, DI wiring (Program.cs)
   └── depends on ↓
exp.Services        Business logic, one folder per domain (Surveys, Organizations, Reports, Email,
                    Squidex, AiAssistant, SurveyResults, …), each exposing an I<Name>Service
   └── depends on ↓
exp.Infrastructure  EF entities, the two DbContexts, and repositories (I<Name>Repository / <Name>Repository)
   └── depends on ↓
exp.Models          ViewModels + AutoMapper helpers (no project dependencies)
```

All services and repositories are registered **explicitly** in `exp.Backend/Program.cs` (`AddScoped`
per type) — there is no assembly-scan auto-registration.

### Two DbContexts, one database

Both contexts point at the **same** PostgreSQL database:

- **`ApplicationDbContext`** — ASP.NET Identity tables under the `auth` schema. Code-first, with EF
  migrations (`exp.Backend/Data/Migrations`).
- **`SurveyDBContext`** — all survey/organisation/response data. **Database-first / scaffolded**
  (a partial class in `exp.Infrastructure/Context`); it has **no** migrations. Survey schema changes
  are applied via the raw SQL scripts in `exp.Infrastructure/Context/*.txt`.

## Prerequisites

- **.NET 8 SDK**
- **PostgreSQL** (connection string is read from Azure Key Vault — see Configuration)
- Access to an **Azure Key Vault** containing the app's secrets
- Visual Studio 2022 or the `dotnet` CLI

## Configuration

Almost all real configuration is loaded from **Azure Key Vault** at startup into a `VaultSettings`
singleton — **not** from `appsettings.json`. `appsettings.json` contains only the Key Vault bootstrap
coordinates and non-secret JWT audience/issuer.

Provide the Key Vault bootstrap values (via `appsettings.json`, user-secrets, or environment
variables) under the `KeyVault` section:

| Key                            | Purpose                                              |
| ------------------------------ | ---------------------------------------------------- |
| `KeyVault:KeyVaultURL`         | Key Vault base URL                                   |
| `KeyVault:ClientId`            | Service principal (app registration) client ID       |
| `KeyVault:ClientSecret`        | Service principal client secret                      |
| `KeyVault:DirectoryId`         | Azure AD tenant (directory) ID                        |
| `KeyVault:DataProtectionKeyId` | Key Vault **key** identifier used to protect DP keys  |

The following **secrets** are then read from the vault at startup: `ConnectionString`,
`JWTTokenSecret`, SMTP settings (`SmtpHost`/`SmtpPort`/`EmailFrom`/`SmtpUser`/`SmtpPass`), Squidex
settings (`SquidexClientId`/`SquidexDomain`/`SquidexClientSecret`), `ApplicationUrl`, `EmailContact`,
`RecaptchaSecretKey`, and the AI/Copilot integration URLs and bearer tokens.

## Getting started

```sh
# from the repository root
dotnet restore exp.Surveys.sln
dotnet build exp.Surveys.sln -c Debug
dotnet run --project exp.Backend
```

The API listens on **https://localhost:7260** (and `http://localhost:5260`). In `Development`, Swagger
UI is available at **https://localhost:7260/swagger**. The frontend dev server proxies to this host.

### Database migrations

Migrations exist **only** for the Identity/auth context:

```sh
dotnet ef migrations add <Name> --project exp.Backend --context ApplicationDbContext
dotnet ef database update       --project exp.Backend --context ApplicationDbContext
```

`SurveyDBContext` is scaffolded — apply survey schema changes using the SQL in
`exp.Infrastructure/Context/*.txt` (`Scripts.txt`, `Script_v2.txt`, `InsertScript.txt`).

## Key concepts

- **Authentication** — JWT bearer is the primary scheme. Tokens carry a `security_stamp`; a token
  whose stamp no longer matches the user is rejected server-side (enables instant invalidation).
  Refresh happens client-side against `/api/Auth/refresh-token`.
- **Multi-tenancy** — a user's organisation is read from claims via `User.GetOrganisationID()` and
  used to scope data throughout controllers and services.
- **Roles** — string-based: `Admin`, `User`, and `Guest` (survey respondents), used in
  `[Authorize(Roles = "...")]` attributes.
- **Survey results** use a strategy pattern: implementations of `ISurveyTypeResult`
  (`ScoreCalculator`, `RuleEngineService`) are selected at runtime by `SurveyResultResolver`.
- **AI assistant** streams over SignalR at `/hubs/assistant`; the JWT is passed as an
  `access_token` query-string parameter because the WebSocket handshake can't carry an auth header.

## Testing

There is currently no automated test project in the solution.

## CI/CD

`azure-pipelines.yml` builds the solution on `windows-latest` and runs **SonarQube** analysis. The
pipeline removes `exp.Frontend` before building — the .NET build and Sonar analysis cover the backend
only; the frontend is built and deployed separately.

## Data onboarding tool

`OnBoardingOcctetForNewVersion/` is a **separate** .NET console app (its own solution) used to migrate
data from the old OCCTET schema to the new one. It defines two DbContexts (old/new) and is a one-off
utility, not part of the running system.

## Repository map

```
exp.Backend/           ASP.NET Core API host (Program.cs, Controllers, Hubs, Auth, Helpers)
exp.Services/          Business-logic services
exp.Infrastructure/    EF entities, DbContexts, repositories
exp.Models/            ViewModels + AutoMapper helpers
exp.Frontend/          Vue 3 SPA (see its own README)
OnBoardingOcctetForNewVersion/   One-off data migration console app
azure-pipelines.yml    CI build + SonarQube
```
