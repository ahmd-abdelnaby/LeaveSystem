# Architecture Blueprint: ELMS (.NET 8 & SQL Server)

## 1. Clean Architecture Layers
*   **Domain**: Pure logic, Entities, Aggregates, Domain Events.
*   **Application**: MediatR Commands/Queries, Validation, Sagas.
*   **Infrastructure**: EF Core, SQL Server, External APIs.
*   **WebAPI**: Controllers, Auth, Middleware.

## 2. Persistence Strategy
*   **Aggregate Roots**: `EmployeeAccount` and `LeaveRequest`.
*   **Repositories**: Per Aggregate Root, returning rich domain objects.
*   **UoW**: Atomic transactions via EF Core `SaveChangesAsync`.
*   **Concurrency**: Optimistic locking using SQL Server `rowversion`.

## 3. Security Model (RBAC)
*   **Roles**: Employee, Manager, HR.
*   **Auth**: Policy-based. Managers can only access direct report data.
*   **Audit**: Ledger-based balance tracking (Immutable).

## 4. Exception & Logging
*   **Middleware**: Centralized `ProblemDetails` response.
*   **Serilog**: Structured logs with Context (CorrelationId, EmployeeId).

## 5. Testing
*   **Domain**: 100% logic coverage (Unit).
*   **Infrastructure**: Real DB testing with Testcontainers (Integration).
*   **API**: Full flow validation (E2E).
