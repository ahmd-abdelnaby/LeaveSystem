using System;
using System.Collections.Generic;
using System.Linq;
using ELMS.Domain.Common;
using ELMS.Domain.Exceptions;

namespace ELMS.Domain.Aggregates;

public class EmployeeAccount : AggregateRoot
{
    public Guid EmployeeId { get; private set; }
    public string LeaveType { get; private set; }
    public decimal CurrentBalance { get; private set; }
    public decimal ReservedBalance { get; private set; }
    public byte[] Version { get; private set; } = Array.Empty<byte>();

    private readonly List<LeaveLedgerEntry> _ledgerEntries = new();
    public IReadOnlyCollection<LeaveLedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    private EmployeeAccount() { }

    public EmployeeAccount(Guid employeeId, string leaveType)
    {
        EmployeeId = employeeId;
        LeaveType = leaveType;
        CurrentBalance = 0;
        ReservedBalance = 0;
    }

    public void Reserve(decimal amount, Guid correlationId)
    {
        if (CurrentBalance - ReservedBalance < amount)
            throw new InsufficientBalanceException();

        ReservedBalance += amount;
    }

    public void Commit(decimal amount, Guid correlationId)
    {
        if (ReservedBalance < amount)
            throw new InvalidOperationException("Cannot commit more than reserved amount.");

        CurrentBalance -= amount;
        ReservedBalance -= amount;

        _ledgerEntries.Add(new LeaveLedgerEntry(Id, "DEBIT", amount, correlationId, "Leave Approved"));
    }

    public void Release(decimal amount, Guid correlationId)
    {
        if (ReservedBalance < amount)
            throw new InvalidOperationException("Cannot release more than reserved amount.");

        ReservedBalance -= amount;
    }

    public void Accrue(decimal amount, string reason)
    {
        CurrentBalance += amount;
        _ledgerEntries.Add(new LeaveLedgerEntry(Id, "ACCRUAL", amount, null, reason));
    }
}

public class LeaveLedgerEntry : Entity
{
    public Guid AccountId { get; private set; }
    public string TransactionType { get; private set; } // ACCRUAL, DEBIT, CREDIT, ADJUSTMENT
    public decimal Amount { get; private set; }
    public Guid? CorrelationId { get; private set; }
    public string? Reason { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LeaveLedgerEntry() { }

    public LeaveLedgerEntry(Guid accountId, string transactionType, decimal amount, Guid? correlationId, string? reason)
    {
        AccountId = accountId;
        TransactionType = transactionType;
        Amount = amount;
        CorrelationId = correlationId;
        Reason = reason;
        CreatedAt = DateTime.UtcNow;
    }
}
