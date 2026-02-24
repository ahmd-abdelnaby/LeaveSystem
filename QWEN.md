# Enterprise Leave Management System (ELMS)

## Project Overview

ELMS is a **.NET 9** enterprise leave management system built using **Clean Architecture** principles. It provides a rules-based engine for managing employee time-off requests, leave balances, and approval workflows with support for multi-entity sharding and global compliance.

### Technology Stack

| Layer | Technology |
|-------|------------|
| **Framework** | .NET 9 |
| **Database** | SQL Server (LocalDB for development) |
| **ORM** | Entity Framework Core 9 |
| **CQRS/Messaging** | MediatR 14 |
| **Validation** | FluentValidation 12 |
| **Architecture** | Clean Architecture (Domain-Driven Design) |

### Solution Structure

```
LeaveSystem/
├── ELMS.sln
├── docs/                          # Documentation
│   ├── ARCHITECTURE_BLUEPRINT.md  # Clean Architecture layers & security model
│   ├── BUSINESS_ANALYSIS.md       # Requirements & stakeholder matrix
│   └── PERSISTENCE_SCHEMA.md      # Database schema design
└── src/
    ├── ELMS.Domain/               # Pure domain logic (no dependencies)
    │   ├── Aggregates/            # Entity & Aggregate Roots
    │   │   ├── EmployeeAccount.cs # Leave balance aggregate
    │   │   └── LeaveRequest.cs    # Leave request aggregate
    │   ├── Common/                # Base entities, ValueObject
    │   ├── Events/                # Domain events
    │   ├── Exceptions/            # Domain exceptions
    │   └── ValueObjects/          # Immutable value objects
    ├── ELMS.Application/          # Use cases & business rules
    │   ├── Common/                # Behaviors, Interfaces
    │   ├── Features/              # CQRS commands & queries
    │   │   ├── LeaveRequests/     # Leave request operations
    │   │   └── LeaveAccounts/     # Balance operations
    │   └── DependencyInjection.cs
    ├── ELMS.Infrastructure/       # Data access & external services
    │   ├── Persistence/           # EF Core DbContext, Migrations
    │   ├── Services/              # External service implementations
    │   └── DependencyInjection.cs
    └── ELMS.WebAPI/               # API layer
        ├── Controllers/           # REST endpoints
        ├── Middleware/            # Exception handling
        └── Program.cs             # Application entry point
```

## Building and Running

### Prerequisites

- .NET 9 SDK
- SQL Server (or LocalDB for development)
- Visual Studio 2022 or VS Code

### Build Commands

```bash
# Restore dependencies
dotnet restore ELMS.sln

# Build solution
dotnet build ELMS.sln

# Run the WebAPI project
dotnet run --project src/ELMS.WebAPI/ELMS.WebAPI.csproj
```

### Database Setup

```bash
# Apply EF Core migrations
dotnet ef database update --project src/ELMS.Infrastructure/ELMS.Infrastructure.csproj --startup-project src/ELMS.WebAPI/ELMS.WebAPI.csproj
```

### Configuration

The connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ELMS_DB;Trusted_Connection=True"
  }
}
```

## Development Conventions

### Architecture Patterns

1. **Clean Architecture**: Strict layer separation (Domain → Application → Infrastructure → WebAPI)
2. **CQRS with MediatR**: Commands and queries are separated into feature folders
3. **Domain-Driven Design**: 
   - Aggregate Roots (`EmployeeAccount`, `LeaveRequest`) enforce invariants
   - Value Objects (`LeavePeriod`) for immutable concepts
   - Domain Events for side-effect notification
4. **Repository Pattern**: DbContext serves as unit-of-work with per-aggregate DbSets

### Coding Standards

- **Nullable Reference Types**: Enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: Enabled (`<ImplicitUsings>enable</ImplicitUsings>`)
- **Private Setters**: Domain entities use `private set` for encapsulation
- **Factory Methods**: Aggregates expose behavior methods instead of public setters

### Key Domain Invariants

| Aggregate | Invariant |
|-----------|-----------|
| `EmployeeAccount` | Balance cannot go negative; reservations must be committed/released |
| `LeaveRequest` | Only draft requests can be submitted; approval follows workflow steps |
| `LeavePeriod` | Start date cannot be after end date; working days must be positive |

### Exception Handling

- **DomainException**: Base class for domain rule violations
- **ValidationException**: FluentValidation errors (HTTP 400)
- **KeyNotFoundException**: Resource not found (HTTP 404)
- Global middleware converts exceptions to `ProblemDetails` responses

### Testing Strategy (Per Architecture Blueprint)

- **Domain**: 100% unit test coverage for aggregate logic
- **Infrastructure**: Integration tests with Testcontainers
- **API**: End-to-end flow validation

## API Endpoints (Planned)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/leave-requests` | Submit a new leave request |
| POST | `/api/leave-requests/{id}/approve` | Approve a pending request |
| POST | `/api/leave-requests/{id}/reject` | Reject a pending request |
| GET | `/api/leave-accounts/{employeeId}` | Get employee leave balance |

## Key Business Concepts

### Leave Lifecycle

1. **Draft** → Employee creates request
2. **Submitted** → Balance reserved, manager approval pending
3. **Approved** → Balance committed, ledger entry created
4. **Rejected** → Reserved balance released

### Balance Management

- **CurrentBalance**: Available leave days
- **ReservedBalance**: Days held during pending approvals
- **Ledger**: Immutable audit trail of all transactions (ACCRUAL, DEBIT, CREDIT, ADJUSTMENT)

### Approval Workflow

- Multi-step approval support via `ApprovalStep` entities
- Sequential approval based on `StepOrder`
- Domain events trigger on final approval
