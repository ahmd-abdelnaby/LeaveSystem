using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ELMS.Application.Common.Interfaces;
using ELMS.Application.Features.LeaveRequests.Commands;
using ELMS.Domain.Aggregates;
using FluentAssertions;
using MockQueryable.Moq;
using Moq;
using Xunit;

namespace ELMS.Application.UnitTests.Features.LeaveRequests.Commands;

public class SubmitLeaveRequestCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly SubmitLeaveRequestCommandHandler _handler;

    public SubmitLeaveRequestCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _handler = new SubmitLeaveRequestCommandHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenAccountNotFound_ShouldThrowException()
    {
        // Arrange
        var command = new SubmitLeaveRequestCommand(
            Guid.NewGuid(), "ANNUAL", DateTime.Today, DateTime.Today.AddDays(1), 2, "Remarks");

        var accounts = new List<EmployeeAccount>().BuildMockDbSet();
        _contextMock.Setup(x => x.EmployeeAccounts).Returns(accounts.Object);

        // Act
        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Employee account not found.");
    }

    [Fact]
    public async Task Handle_WhenValid_ShouldCreateRequestAndReserveBalance()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var leaveType = "ANNUAL";
        var account = new EmployeeAccount(employeeId, leaveType);
        account.Accrue(20, "Allotment");

        var command = new SubmitLeaveRequestCommand(
            employeeId, leaveType, DateTime.Today, DateTime.Today.AddDays(1), 2, "Vacation");

        var accountsMock = new List<EmployeeAccount> { account }.BuildMockDbSet();
        _contextMock.Setup(x => x.EmployeeAccounts).Returns(accountsMock.Object);
        
        var requestsMock = new List<LeaveRequest>().BuildMockDbSet();
        _contextMock.Setup(x => x.LeaveRequests).Returns(requestsMock.Object);

        // Act
        var resultId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultId.Should().NotBeEmpty();
        account.ReservedBalance.Should().Be(2);
        _contextMock.Verify(x => x.LeaveRequests.Add(It.IsAny<LeaveRequest>()), Times.Once);
        _contextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
