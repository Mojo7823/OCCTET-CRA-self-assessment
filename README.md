# OCCTET CRA Self-Assessment

OCCTET is a free, open-source self-assessment platform that helps organisations, especially SMEs,
measure their readiness for the EU Cyber Resilience Act (CRA). Organisations register, complete
structured surveys, and receive scored results and reports.

It is part of the Open CyberSecurity Compliance Toolkit (OCCTET). More at <https://occtet.eu>.

## Repository layout

| Path                  | Description                                                    |
| --------------------- | -------------------------------------------------------------- |
| `exp.Backend/`        | ASP.NET Core 8 Web API: controllers, SignalR hub, auth          |
| `exp.Services/`       | Business logic (surveys, organisations, reports, email, AI)     |
| `exp.Infrastructure/` | EF Core entities, DbContexts, repositories                      |
| `exp.Models/`         | View models and AutoMapper helpers                              |
| `exp.Frontend/`       | Vue 3 + Vite single-page app                                    |

## Tech stack

- **Backend:** .NET 8, Entity Framework Core, PostgreSQL, ASP.NET Identity with JWT, SignalR, Serilog
- **Frontend:** Vue 3, Vite, Vuex, Vue Router, Bootstrap 5
- **Content:** Squidex headless CMS (GraphQL)
- **Secrets:** Azure Key Vault

## Getting started

### Prerequisites

- .NET 8 SDK
- Node.js and npm
- PostgreSQL
- An Azure Key Vault holding the application secrets

### Backend

1. Copy `exp.Backend/appsettings.example.json` to `exp.Backend/appsettings.json` and fill in the
   `KeyVault` section (`KeyVaultURL`, `ClientId`, `ClientSecret`, `DirectoryId`).
2. Add the application secrets to the vault: `ConnectionString`, `JWTTokenSecret`, the SMTP
   settings, the Squidex settings, `ApplicationUrl`, `EmailContact` and `RecaptchaSecretKey`.
3. Run the API:

```sh
dotnet restore exp.Surveys.sln
dotnet run --project exp.Backend
```

The API listens on `https://localhost:7260`, with Swagger UI at `/swagger` in development.

### Database

Identity tables are managed with EF Core migrations:

```sh
dotnet ef database update --project exp.Backend --context ApplicationDbContext
```

The survey schema is created from the SQL script in `exp.Infrastructure/Context/Scripts.txt`.

### Frontend

```sh
cd exp.Frontend
npm install
npm run dev
```

The dev server starts on `http://localhost:5173` and proxies `/api` and `/hubs` to the backend.
Set `VITE_GOOGLE_RECAPCHA_PUBLIC` in `exp.Frontend/.env` to your reCAPTCHA site key.
Run `npm run build` to create a production build in `dist/`.

## Contributing

Contributions are welcome. Fork the repository, make your change on a topic branch, and open a
pull request describing the change and how you tested it. For larger changes, open an issue first.

## License

Licensed under the Apache License 2.0. See [LICENSE.txt](./LICENSE.txt).

## EU funding acknowledgement

The OCCTET project (Grant Agreement No. 101190474) is funded by the European Union under the
Digital Europe Programme.

Funded by the European Union. Views and opinions expressed are however those of the author(s) only
and do not necessarily reflect those of the European Union or the European Cybersecurity
Industrial, Technology and Research Competence Centre. Neither the European Union nor the granting
authority can be held responsible for them.

<p>
  <img src="docs/eu_co_funded_en.png" alt="Co-funded by the European Union" width="400">
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="docs/ecc.png" alt="European Cybersecurity Competence Centre" width="300">
</p>
