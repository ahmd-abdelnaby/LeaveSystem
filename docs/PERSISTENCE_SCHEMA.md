# Persistence Schema: Enterprise Leave Management System (ELMS)

## 1. Overview
This schema uses a Hybrid Relational-Document approach optimized for SQL Server. It prioritizes transactional integrity for balances while using JSON (NVARCHAR(MAX)) for flexible policy metadata.

## 2. Core Tables

### 2.1 Employees
Stores identity and organizational hierarchy.
*   `employee_id`: UNIQUEIDENTIFIER (PK)
*   `legal_entity_id`: NVARCHAR(50) (For multi-entity sharding)
*   `department_id`: NVARCHAR(50) (For capacity guarding)
*   `reports_to_id`: UNIQUEIDENTIFIER (Self-reference for workflow routing)

### 2.2 Leave Accounts (Aggregate Root)
The source of truth for current balances.
*   `current_balance`: DECIMAL(10, 2)
*   `reserved_balance`: DECIMAL(10, 2) (Balance held during pending requests)
*   `version`: rowversion (Optimistic Locking)
*   `policy_metadata`: NVARCHAR(MAX) (JSON Rules for carry-forward, accrual rates)

### 2.3 Leave Ledger (Audit Trail)
Immutable record of all balance movements.
*   `transaction_type`: (ACCRUAL, DEBIT, CREDIT, ADJUSTMENT)
*   `correlation_id`: UNIQUEIDENTIFIER (Links to LeaveRequest)

### 2.4 Leave Requests (Aggregate Root)
*   `status`: (DRAFT, SUBMITTED, APPROVED, REJECTED, CANCELLED)
*   `start_date`: DATE
*   `end_date`: DATE
*   **Overlap Prevention**: Enforced via application logic and SQL triggers/constraints.

### 2.5 Approval Steps
*   `step_order`: Integer (Sequence of approval)
*   `status`: (PENDING, APPROVED, REJECTED)

## 3. Critical Constraints
1.  **Overlap Prevention**: Validated via Domain logic; guarded by SQL triggers to prevent concurrent overlaps.
2.  **Concurrency Control**: SQL Server `rowversion` for optimistic locking on `leave_accounts`.
3.  **Financial Integrity**: Zero-sum balance checks between Ledger and Account balances.
