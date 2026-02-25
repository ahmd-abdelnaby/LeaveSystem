using System;
using ELMS.Domain.Aggregates;
using ELMS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ELMS.Domain.UnitTests.Aggregates;

public class LeaveRequestTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDraftStatus()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var leaveType = "ANNUAL";
        var period = new LeavePeriod(DateTime.Today, DateTime.Today.AddDays(1), 2);

        // Act
        var leaveRequest = new LeaveRequest(employeeId, leaveType, period, "Vacation");

        // Assert
        leaveRequest.Status.Should().Be(LeaveRequestStatus.Draft);
        leaveRequest.EmployeeId.Should().Be(employeeId);
        leaveRequest.LeaveType.Should().Be(leaveType);
        leaveRequest.Period.Should().Be(period);
    }

    [Fact]
    public void Submit_ShouldChangeStatusToSubmitted()
    {
        // Arrange
        var leaveRequest = CreateDraftRequest();

        // Act
        leaveRequest.Submit();

        // Assert
        leaveRequest.Status.Should().Be(LeaveRequestStatus.Submitted);
        leaveRequest.ApprovalSteps.Should().HaveCount(1);
        leaveRequest.ApprovalSteps.Should().ContainSingle(s => s.StepOrder == 1 && s.Status == "Pending");
    }

    [Fact]
    public void Submit_WhenNotDraft_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var leaveRequest = CreateDraftRequest();
        leaveRequest.Submit();

        // Act
        Action act = () => leaveRequest.Submit();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Only draft requests can be submitted.");
    }

    [Fact]
    public void Approve_WhenSubmitted_ShouldTransitionToApproved()
    {
        // Arrange
        var leaveRequest = CreateDraftRequest();
        leaveRequest.Submit();
        var approverId = Guid.NewGuid();

        // Act
        leaveRequest.Approve(approverId, "Approved by manager");

        // Assert
        leaveRequest.Status.Should().Be(LeaveRequestStatus.Approved);
        var step = leaveRequest.ApprovalSteps.First();
        step.Status.Should().Be("Approved");
        step.ApproverId.Should().Be(approverId);
    }

    private LeaveRequest CreateDraftRequest()
    {
        return new LeaveRequest(
            Guid.NewGuid(),
            "ANNUAL",
            new LeavePeriod(DateTime.Today, DateTime.Today.AddDays(1), 2),
            "Test remarks"
        );
    }
}
