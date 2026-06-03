# NestMate - Smart Shared-Living Management Platform

A production-style ASP.NET Core Web API backend for managing shared living expenses, budgets, notes, and borrowed items among flatmates.

---

## Quick Start

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 / VS Code

### Run the Project
```bash
cd C:\Projects\NestMate\NestMate.API

# Apply database migrations
dotnet ef migrations add InitialCreate
dotnet ef database update

# Run the application
dotnet run
```

Open browser: `https://localhost:5001` (Swagger UI loads at root)

---

## Architecture Explanation

```
NestMate.API/
├── Controllers/     → Receives HTTP requests, calls services, returns responses
├── Services/        → Contains business logic (the "brain" of the app)
├── Repositories/    → Handles database operations (generic CRUD)
├── Models/          → Entity classes that map to database tables
├── DTOs/            → Data Transfer Objects (what clients send/receive)
├── Data/            → DbContext (bridge between C# and database)
├── Middleware/      → Intercepts requests/responses (error handling)
├── Helpers/         → Utility classes (JWT generation)
└── Program.cs       → App entry point and service configuration
```

### Why Layered Architecture?

| Layer | Purpose | Analogy |
|-------|---------|---------|
| **Controllers** | Handle HTTP requests/responses | Reception desk |
| **Services** | Business logic and rules | Manager |
| **Repositories** | Database access | Filing cabinet |
| **Models** | Data structure definitions | Blueprint |
| **DTOs** | Shape data for API communication | Envelope |

### Request Flow
```
Client Request → Controller → Service → Repository → Database
                                                        ↓
Client Response ← Controller ← Service ← Repository ← Database
```

---

## Key Concepts Explained

### Dependency Injection (DI)
Instead of creating objects manually (`new AuthService()`), we register them in `Program.cs` and ASP.NET Core automatically provides them:
```csharp
builder.Services.AddScoped<IAuthService, AuthService>();
```
**Why?** Loose coupling, testability, and the framework manages object lifetimes.

### async/await
Database calls are **asynchronous** — while waiting for the database, the server can handle other requests:
```csharp
var user = await _context.Users.FindAsync(id); // Non-blocking!
```
**Why?** Better performance under load. Without async, each request blocks a thread.

### DTOs (Data Transfer Objects)
DTOs separate what the API exposes from the database model:
- `RegisterDto` → what the client sends (no Id, no PasswordHash)
- `AuthResponseDto` → what the API returns (token, no password)

**Why?** Security (never expose PasswordHash), flexibility, validation.

### JWT Authentication
1. User logs in → server generates a signed token
2. Client stores the token
3. Client sends token in `Authorization: Bearer <token>` header
4. Server validates the token on each request

### Entity Framework Core (Code-First)
You write C# classes → EF Core generates database tables:
```csharp
public class User { ... } → Creates "Users" table
```
**Migrations** track schema changes over time (like Git for your database).

---

## Database Setup & Migrations

```bash
# Install EF Core CLI tool (one-time)
dotnet tool install --global dotnet-ef

# Create migration (generates SQL from your C# models)
dotnet ef migrations add InitialCreate

# Apply migration to database (creates tables)
dotnet ef database update

# If you change a model later:
dotnet ef migrations add AddedNewField
dotnet ef database update
```

### Connection String (appsettings.json)
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=NestMateDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
- `Server=localhost` → SQL Server on your machine
- `Database=NestMateDb` → database name (auto-created)
- `Trusted_Connection=True` → uses Windows authentication

---

## API Endpoints

### Authentication (Public - No token needed)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login and get JWT token |

### Flats (Protected - Token required)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/flats` | Create a new flat |
| POST | `/api/flats/join` | Join flat with code |
| GET | `/api/flats/my-flat` | Get your flat details |
| GET | `/api/flats/{flatId}` | Get flat by ID (Admin) |

### Expenses (Protected)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/expenses` | Add expense with split |
| GET | `/api/expenses/flat/{flatId}` | Get flat expenses |
| GET | `/api/expenses/flat/{flatId}/monthly?year=2024&month=6` | Monthly history |

### Budgets (Protected)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/budgets` | Set monthly budget |
| GET | `/api/budgets/status` | Get spending analytics |

### Notes (Protected)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/notes` | Create note |
| PUT | `/api/notes/{noteId}` | Update note |
| DELETE | `/api/notes/{noteId}` | Delete note |
| GET | `/api/notes/my-notes` | Get personal notes |
| GET | `/api/notes/shared/{flatId}` | Get shared notes |

### Borrowed Items (Protected)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/borroweditems` | Add borrowed item |
| PUT | `/api/borroweditems/{itemId}/return` | Mark returned |
| GET | `/api/borroweditems/lent` | Items you lent |
| GET | `/api/borroweditems/borrowed` | Items you borrowed |

---

## Sample API Requests & Responses

### Register
```json
// POST /api/auth/register
// Request:
{
  "name": "Janhavi Dubey",
  "email": "janhavi@example.com",
  "password": "MyPassword123"
}

// Response (200 OK):
{
  "userId": 1,
  "name": "Janhavi Dubey",
  "email": "janhavi@example.com",
  "role": "Member",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Add Expense (Equal Split)
```json
// POST /api/expenses
// Headers: Authorization: Bearer <token>
// Request:
{
  "amount": 1500.00,
  "category": "Groceries",
  "description": "Weekly groceries from DMart",
  "splitType": "Equal"
}

// Response (201 Created):
{
  "id": 1,
  "amount": 1500.00,
  "category": "Groceries",
  "description": "Weekly groceries from DMart",
  "createdDate": "2024-06-15T10:30:00Z",
  "paidByUserName": "Janhavi Dubey",
  "paidByUserId": 1,
  "splits": [
    { "userId": 1, "userName": "Janhavi Dubey", "shareAmount": 500.00 },
    { "userId": 2, "userName": "Ravi Kumar", "shareAmount": 500.00 },
    { "userId": 3, "userName": "Priya Singh", "shareAmount": 500.00 }
  ]
}
```

### Budget Status
```json
// GET /api/budgets/status
// Response:
{
  "monthlyBudget": 10000.00,
  "totalSpentThisMonth": 7500.00,
  "remainingBudget": 2500.00,
  "spendingPercentage": 75.0,
  "isOverBudget": false,
  "status": "Safe"
}
```

---

## Testing in Swagger

1. Run the app: `dotnet run`
2. Open `https://localhost:5001` in your browser
3. **Register** a user via `/api/auth/register`
4. Copy the `token` from the response
5. Click the **"Authorize"** button (🔒) in Swagger
6. Paste: `<your-token-here>` (without "Bearer" prefix)
7. Now all protected endpoints will work!

---

## Entity Relationships (Database Diagram)

```
┌─────────┐     1:N     ┌──────────┐     1:N     ┌──────────────┐
│  Flat   │────────────→│   User   │────────────→│   Expense    │
└─────────┘             └──────────┘             └──────────────┘
     │                       │                         │
     │ 1:N                   │ 1:N                     │ 1:N
     ↓                       ↓                         ↓
┌─────────────┐       ┌──────────┐            ┌──────────────┐
│ Shared Notes│       │   Note   │            │ ExpenseSplit │
└─────────────┘       └──────────┘            └──────────────┘
                           │
                           │
                      ┌────────────┐
                      │BorrowedItem│
                      └────────────┘
```

---

## Packages Used

| Package | Purpose |
|---------|---------|
| `Microsoft.EntityFrameworkCore.SqlServer` | SQL Server database provider |
| `Microsoft.EntityFrameworkCore.Tools` | CLI tools for migrations |
| `Microsoft.EntityFrameworkCore.Design` | Design-time support |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT token validation |
| `Swashbuckle.AspNetCore` | Swagger/OpenAPI documentation |
| `BCrypt.Net-Next` | Secure password hashing |

---

## Coding Standards Applied

- **SOLID Principles**: Interface segregation (IAuthService), Dependency Inversion (DI)
- **Clean Naming**: PascalCase for public members, descriptive names
- **Async/Await**: All database operations are non-blocking
- **Separation of Concerns**: Each layer has a single responsibility
- **Validation**: Data annotations on DTOs (`[Required]`, `[EmailAddress]`, `[Range]`)
- **Security**: Password hashing (BCrypt), JWT auth, no sensitive data in responses

---

## Next Steps (Interview Talking Points)

1. **Add Unit Tests** — Mock services with interfaces
2. **Add Rate Limiting** — Prevent API abuse
3. **Add Caching** — Redis for frequently accessed data
4. **Add Background Jobs** — Hangfire for reminders
5. **Add Email Notifications** — Budget alerts
6. **Containerize** — Docker + Docker Compose
7. **Deploy** — Azure App Service + Azure SQL
