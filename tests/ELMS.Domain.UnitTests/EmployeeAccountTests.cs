using System;
using ELMS.Domain.Aggregates;
using ELMS.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace ELMS.Domain.UnitTests.Aggregates;

public class EmployeeAccountTests
{
    [Fact]
    public void Accrue_ShouldIncreaseCurrentBalance()
    {
        // Arrange
        var account = new EmployeeAccount(Guid.NewGuid(), "ANNUAL");

        // Act
        account.Accrue(20, "Yearly Allotment");

        // Assert
        account.CurrentBalance.Should().Be(20);
        account.LedgerEntries.Should().HaveCount(1);
        account.LedgerEntries.First().TransactionType.Should().Be("ACCRUAL");
    }

    [Fact]
    public void Reserve_WhenBalanceSufficient_ShouldIncreaseReservedBalance()
    {
        // Arrange
        var account = new EmployeeAccount(Guid.NewGuid(), "ANNUAL");
        account.Accrue(20, "Allotment");

        // Act
        account.Reserve(5, Guid.NewGuid());

        // Assert
        account.ReservedBalance.Should().Be(5);
        account.CurrentBalance.Should().Be(20);
    }

    [Fact]
    public void Reserve_WhenBalanceInsufficient_ShouldThrowInsufficientBalanceException()
    {
        // Arrange
        var account = new EmployeeAccount(Guid.NewGuid(), "ANNUAL");
        account.Accrue(2, "Allotment");

        // Act
        Action act = () => account.Reserve(5, Guid.NewGuid());

        // Assert
        act.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Commit_ShouldDecreaseCurrentAndReservedBalances()
    {
        // Arrange
        var account = new EmployeeAccount(Guid.NewGuid(), "ANNUAL");
        account.Accrue(20, "Allotment");
        var correlationId = Guid.NewGuid();
        account.Reserve(5, correlationId);

        // Act
        account.Commit(5, correlationId);

        // Assert
        account.CurrentBalance.Should().Be(15);
        account.ReservedBalance.Should().Be(0);
        account.LedgerEntries.Should().HaveCount(2); // Accrual + Debit
        account.LedgerEntries.Should().Contain(e => e.TransactionType == "DEBIT" && e.Amount == 5);
    }
}
