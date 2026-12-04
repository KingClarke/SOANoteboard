# SOANoteboard

A REST API for managing projects, tasks and categories, built with ASP.NET Core as part of the
SD4 Service Oriented Architecture assessment.

- **Student:** Luke Clarke (D00267783)
- **Module:** SD4 - Service Oriented Architecture, 2026/27
- **Deployed at:** https://soanoteboard-lukeclarke-amhmdzepg0apdmca.spaincentral-01.azurewebsites.net

---

## 1. Overview

SOANoteboard lets a user keep a personal board of projects, with tasks inside each project and
optional categories to group tasks. Every user can only see and modify their own projects and
tasks.

The API follows a CRUD pattern across four resources: **Projects**, **Tasks**, **Categories** and **Users**, and uses JWT bearer tokens for authentication.

---

## 2. Architecture

The project is a single ASP.NET Core application organised into layers. Each layer only talks to
the one below it.

```
HTTP request
    
Controller            Controllers/      Translates HTTP to method calls. No business logic.
  
Service (interface)   Interfaces/ + Services/
                      Business rules, validation, and DTO <-> entity mapping.
  
Repository (interface) Interfaces/ + Repositories/
                      The only layer that knows about core and the database.
  
DbContext             Models/Context.cs
  
SQLite database       noteboard.db
```

Key points:

- Controllers depend on **interfaces** (`IProjectService`, `ITaskService`, ...), never on
  concrete classes.
- The **service layer speaks DTOs**; the **repository layer speaks entities**. Mapping happens
  in the service and nowhere else.
- Because the repository is an interface, the service can be unit tested with a mock and no
  database.

### Folder layout

```
SOANoteboard/
  Controllers/    API endpoints
  Dtos/           Request and response shapes
  Exceptions/     NotFoundException, ConflictException
  Interfaces/     Service and repository contracts
  Middleware/     Exception handling (maps exceptions to status codes)
  Models/         Entities and the DbContext
  Repositories/   EF Core data access
  Services/       Business logic
  Migrations/     EF Core migrations (the database schema, versioned)
SOANoteboard.Tests/   xUnit unit tests
postman/              Postman collection and environments
```

---

## 3. Technology

| Purpose | Technology |
|---|---|
| Framework | ASP.NET Core 10 (controllers) |
| ORM | Entity Framework Core 10 |
| Database | SQLite (file-based, persistent) |
| Authentication | JWT bearer tokens |
| Password hashing | `PasswordHasher<User>` (PBKDF2) |
| Unit testing | xUnit |
| API testing | Postman |
| Hosting | Azure App Service (Linux) |

---

## 4. Data model

Four tables, with two one-to-many relationships and one optional relationship:

```
User 1 -----< Project 1 -----< TaskItem >----- 1 Category
```

| Table | Key fields |
|---|---|
| `Users` | `Id`, `Email` (unique), `DisplayName`, `PasswordHash`, `CreatedAt` |
| `Projects` | `Id`, `OwnerId` -> Users, `Name`, `Description`, `CreatedAt` |
| `Tasks` | `Id`, `ProjectId` -> Projects, `CategoryId` -> Categories (nullable), `Title`, `IsComplete`, `DueDate`, `CreatedAt` |
| `Categories` | `Id`, `Name`, `Color` |

Relationships are configured explicitly in `Context.OnModelCreating`:

- Deleting a **User** deletes their **Projects** (cascade).
- Deleting a **Project** deletes its **Tasks** (cascade).
- Deleting a **Category** keeps its tasks but clears their `CategoryId` (`SetNull`).

---

## 5. Endpoints

All endpoints except `register` and `login` require a valid JWT in the
`Authorization: Bearer <token>` header.

### Authentication

| Method | Route | Body | Success |
|---|---|---|---|
| POST | `/api/auth/register` | `email`, `displayName`, `password` | 200 + token |
| POST | `/api/auth/login` | `email`, `password` | 200 + token |

### Projects

| Method | Route | Success |
|---|---|---|
| GET | `/api/projects` | 200 |
| GET | `/api/projects/{id}` | 200 |
| POST | `/api/projects` | 201 |
| PUT | `/api/projects/{id}` | 200 |
| DELETE | `/api/projects/{id}` | 204 |

### Tasks (nested under a project)

| Method | Route | Success |
|---|---|---|
| GET | `/api/projects/{projectId}/tasks` | 200 |
| GET | `/api/projects/{projectId}/tasks/{id}` | 200 |
| POST | `/api/projects/{projectId}/tasks` | 201 |
| PUT | `/api/projects/{projectId}/tasks/{id}` | 200 |
| DELETE | `/api/projects/{projectId}/tasks/{id}` | 204 |

### Categories

| Method | Route | Success |
|---|---|---|
| GET | `/api/categories` | 200 |
| GET | `/api/categories/{id}` | 200 |
| POST | `/api/categories` | 201 |
| PUT | `/api/categories/{id}` | 200 |
| DELETE | `/api/categories/{id}` | 204 |

### Users

| Method | Route | Success |
|---|---|---|
| GET | `/api/users` | 200 |
| GET | `/api/users/{id}` | 200 |
| POST | `/api/users` | 201 |
| PUT | `/api/users/{id}` | 200 |
| DELETE | `/api/users/{id}` | 204 |

### Status codes used

| Code | Meaning in this API |
|---|---|
| 200 | Request succeeded |
| 201 | Resource created (includes a `Location` header) |
| 204 | Deleted successfully, no body |
| 400 | Validation failed (automatic, from data annotations) |
| 401 | Missing or invalid token |
| 404 | Not found, **or** the resource belongs to another user |
| 409 | Conflict, e.g. a duplicate project name |

---

## 6. Running the project locally

Requirements: .NET 10 SDK.

```bash
# 1. Restore packages
dotnet restore

# 2. Create the database and apply migrations
cd SOANoteboard
dotnet ef database update

# 3. Run
dotnet run
```

The API listens on `https://localhost:7242` (see `Properties/launchSettings.json`).

The database is a SQLite file (`noteboard.db`) created by the migration. **It is not committed to
git**, it is rebuilt by `dotnet ef database update`, which also inserts the seed data defined in
`Context.OnModelCreating`.

There is no usable seeded login; register an account through `POST /api/auth/register`.

### Configuration

| Setting | Where |
|---|---|
| `ConnectionStrings:Default` | `appsettings.json` |
| `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` | `appsettings.Development.json` locally; **App Service application settings** in Azure |

These are supplied as environment variables in production (`Jwt__Key`), not committed files.

---

## 7. Testing

### Unit tests

```bash
dotnet test
```

Nine xUnit tests cover `ProjectService`, with `IProjectRepository`. They verify
the business rules, duplicate names, ownership checks, not-found handling and DTO mapping.

Because the repository is mocked, the tests run in well under a second and need no database or
web server.

### Postman

Import the two files in `postman/`:

1. `SOANoteboard.postman_collection.json`
2. `SOANoteboard-Local.postman_environment.json` (or the Azure environment)

Then select the environment, run **Auth -> Login** (it stores the token automatically), and work
through the folders. The collection includes deliberate failure cases:

- 401 with no token
- 400 with an empty project name
- 409 when creating a duplicate project name
- 404 for an unknown project
- 404 for a task requested under the wrong project

Each request has a `pm.test` assertion, so a correct response shows a green test result.

---

## 8. Design decisions

**SQLite rather than SQL Server.** No server to install, the whole database is one file, and it
deploys to App Service without extra configuration. For a larger system I would use Azure SQL as
the repository interface means only the `DbContext` registration and the connection string change.

**DTOs separate from entities.** Entities are the storage shape; DTOs are the wire shape. This
prevents over-posting (a client cannot set `OwnerId` or `CreatedAt`) and prevents leaking
`PasswordHash`. `UserReadDto` simply has no such property.

**Repository and service interfaces.** The brief requires data storage to be separated by
interfaces; it also makes the business logic testable with mocks and makes the storage
implementation replaceable.

**JWT rather than full ASP.NET Core Identity.** The requirement is authentication appropriate to
the service. JWT with `PasswordHasher` covers registration, login and authorisation without
Identity's additional tables and configuration, and every part of it can be explained.

**Ownership enforced in the service, not the controller.** `GetOwnedProjectAsync` is the single
place that decides whether the caller may touch a project. A foreign project returns **404, not
403**, so the API does not reveal that the record exists.

**Categories are shared reference data.** `Category` has no `OwnerId`, so categories are global
rather than per-user. This is a deliberate simplification; per-user categories would need an
`OwnerId` column and the same ownership checks used for projects.

---

## 9. Known limitations

- Project names are unique per user but the check is case-sensitive in SQLite (`"Thesis"` and
  `"thesis"` can coexist).
- The seed user's password hash is a placeholder string, so it cannot log in. Accounts are created
  via `/api/auth/register`.
- The SQLite file is stored at `/home/noteboard.db` on App Service. It survives restarts but is
  not replicated, so it is not suitable for a scaled-out deployment.
- No refresh tokens; tokens expire after two hours and the user must log in again.

---

## 10. References

Microsoft documentation used while building this project:

- Entity Framework Core - Modelling relationships:
  https://learn.microsoft.com/en-us/ef/core/modeling/relationships
- ASP.NET Web API - Using Web API with Entity Framework (part 3):
  https://learn.microsoft.com/en-us/aspnet/web-api/overview/data/using-web-api-with-entity-framework/part-3
- ASP.NET Core - Create a web API with controllers:
  https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api
- ASP.NET Core - Configure JWT bearer authentication:
  https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication
