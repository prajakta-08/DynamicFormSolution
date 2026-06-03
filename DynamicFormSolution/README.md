# Dynamic Form — .NET Core Technical Assessment

Database-driven dynamic form system: a **.NET 8 Web API** serves form configuration from SQL Server, and a **React** client renders fields, validation, and submission with no front-end code changes when the schema changes.

## Features

- **GET `/api/form-config`** — Returns field definitions, dropdown options, defaults, and validation rules (JWT required)
- **POST `/api/form-submit`** — Server-side validation and persistence of submissions
- **POST `/api/auth/login`** — JWT authentication (demo user seeded on first run)
- Client-side validation with required asterisks, inline errors, and disabled submit until valid
- Versioned `FormDefinitions` schema extensible for new input types (radio, date, file, etc.)
- Swagger UI, xUnit tests, Docker Compose (SQL Server + API)

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) or **LocalDB** (default connection uses `(localdb)\mssqllocaldb`)
- [Node.js 18+](https://nodejs.org/) (for the React client)

## Quick Start

### 1. API

```powershell
cd DynamicFormSolution
dotnet restore
dotnet ef database update --project DynamicForm.Infrastructure --startup-project DynamicForm.Api
dotnet run --project DynamicForm.Api
```

API: **http://localhost:5000**  
Swagger: **http://localhost:5000/swagger**

On first run, EF migrations apply and seed data loads the **Claim Details** form. A demo user is created:

| Username | Password   |
|----------|------------|
| `demo`   | `Demo@123` |

### 2. React client

```powershell
cd client
npm install
npm run dev
```

UI: **http://localhost:5173** (proxies `/api` to the API)

Sign in with the demo credentials, then use the dynamic form.

### 3. Run tests

```powershell
dotnet test
```

## API Examples

### Login

```http
POST /api/auth/login
Content-Type: application/json

{ "username": "demo", "password": "Demo@123" }
```

### Form config

```http
GET /api/form-config?formName=claim-details
Authorization: Bearer {token}
```

### Submit

```http
POST /api/form-submit
Authorization: Bearer {token}
Content-Type: application/json

{
  "formId": 1,
  "values": {
    "imageNo": "IMG-2024-0042",
    "taxId": "TX-12345",
    "providerType": "Non PAR",
    "state": "Karnataka",
    "remarks": "",
    "outcome": "Complete",
    "assignedTo": ""
  }
}
```

## Project Structure

```
DynamicFormSolution/
├── DynamicForm.Api/           # Web API, JWT, Swagger, controllers
├── DynamicForm.Core/          # Entities, DTOs, interfaces
├── DynamicForm.Infrastructure/# EF Core, services, migrations, seed
├── DynamicForm.Tests/         # Unit tests (validation)
├── client/                    # React + Vite dynamic form UI
├── database/
│   ├── schema.sql             # SQL table design
│   └── form-config-schema.json
├── docker-compose.yml
└── README.md
```

## Configuration

`DynamicForm.Api/appsettings.json`:

| Setting | Description |
|---------|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `Jwt:Key` | Signing key (min 32 characters) |
| `Jwt:Issuer` / `Jwt:Audience` | Token validation |
| `Cors:AllowedOrigins` | Front-end origins (default `http://localhost:5173`) |

## Docker

```powershell
docker compose up --build
```

API listens on **http://localhost:5000** with SQL Server on port **1433**.

## Adding Fields (no code change)

Insert rows into `FormFields` and `FieldOptions` (or add a new `FormDefinition` version). Restart is not required—the client fetches config on load.

Example validation JSON on a field:

```json
{ "required": true, "maxLength": 50, "regex": "^[A-Z0-9\\-]+$", "regexMessage": "Invalid format" }
```

## Deliverables Checklist

| # | Deliverable | Location |
|---|-------------|----------|
| 1 | Dynamic form UI | `client/src/components/DynamicForm.tsx` |
| 2 | DB / JSON schema | `database/schema.sql`, `database/form-config-schema.json` |
| 3 | POST form submit | `FormController` → `POST /api/form-submit` |
| 4 | GET form config | `FormController` → `GET /api/form-config` |
| 5 | Setup guide | This README |

## License

Assessment submission — confidential candidate use.
