using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ELMS.Application.Common.Interfaces;
using ELMS.Application.Features.LeaveRequests.Commands;
using ELMS.Domain.Aggregates;
using ELMS.Domain.ValueObjects;
using FluentAssertions;
using MockQueryable.Moq;
using Moq;
using Xunit;

namespace ELMS.Application.UnitTests.Features.LeaveRequests.Commands;

public class ApproveLeaveRequestCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly ApproveLeaveRequestCommandHandler _handler;

    public ApproveLeaveRequestCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _handler = new ApproveLeaveRequestCommandHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidApproval_ShouldUpdateStatusAndCommitBalance()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var leaveType = "ANNUAL";
        var account = new EmployeeAccount(employeeId, leaveType);
        account.Accrue(20, "Allotment");
        
        var period = new LeavePeriod(DateTime.Today, DateTime.Today.AddDays(1), 2);
        var leaveRequest = new LeaveRequest(employeeId, leaveType, period, "Vacation");
        leaveRequest.Submit();
        
        account.Reserve(2, leaveRequest.Id);

        var accountsMock = new List<EmployeeAccount> { account }.BuildMockDbSet();
        var requestsMock = new List<LeaveRequest> { leaveRequest }.BuildMockDbSet();

        _contextMock.Setup(x => x.EmployeeAccounts).Returns(accountsMock.Object);
        _contextMock.Setup(x => x.LeaveRequests).Returns(requestsMock.Object);

        var command = new ApproveLeaveRequestCommand(leaveRequest.Id, Guid.NewGuid(), "Approved!");

        // Act
        var resultId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultId.Should().Be(leaveRequest.Id);
        leaveRequest.Status.Should().Be(LeaveRequestStatus.Approved);
        account.CurrentBalance.Should().Be(18);
        account.ReservedBalance.Should().Be(0);
        
        _contextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
