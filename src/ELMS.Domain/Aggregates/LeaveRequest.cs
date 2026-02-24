using System;
using System.Collections.Generic;
using System.Linq;
using ELMS.Domain.Common;
using ELMS.Domain.ValueObjects;

namespace ELMS.Domain.Aggregates;

public class LeaveRequest : AggregateRoot
{
    public Guid EmployeeId { get; private set; }
    public string LeaveType { get; private set; }
    public LeavePeriod Period { get; private set; }
    public LeaveRequestStatus Status { get; private set; }
    public string? Remarks { get; private set; }
    
    private readonly List<ApprovalStep> _approvalSteps = new();
    public IReadOnlyCollection<ApprovalStep> ApprovalSteps => _approvalSteps.AsReadOnly();

    private LeaveRequest() { }

    public LeaveRequest(Guid employeeId, string leaveType, LeavePeriod period, string? remarks = null)
    {
        EmployeeId = employeeId;
        LeaveType = leaveType;
        Period = period;
        Remarks = remarks;
        Status = LeaveRequestStatus.Draft;
    }

    public void Submit()
    {
        if (Status != LeaveRequestStatus.Draft)
            throw new InvalidOperationException("Only draft requests can be submitted.");

        Status = LeaveRequestStatus.Submitted;
        
        // Default: Add a single Manager approval step
        _approvalSteps.Add(new ApprovalStep(1));
    }

    public void Approve(Guid approverId, string? comment)
    {
        if (Status != LeaveRequestStatus.Submitted && Status != LeaveRequestStatus.AwaitingReview)
            throw new InvalidOperationException("Request is not in a state that can be approved.");

        var currentStep = _approvalSteps
            .OrderBy(x => x.StepOrder)
            .FirstOrDefault(x => x.Status == "Pending");

        if (currentStep == null)
            throw new InvalidOperationException("No pending approval steps found.");

        currentStep.Complete(approverId, "Approved", comment);

        // If all steps are complete, transition to Approved
        if (_approvalSteps.All(x => x.Status == "Approved"))
        {
            Status = LeaveRequestStatus.Approved;
            AddDomainEvent(new Events.LeaveRequestApprovedEvent(Id, EmployeeId, LeaveType, Period.WorkingDaysCount));
        }
        else
        {
            Status = LeaveRequestStatus.AwaitingReview;
        }
    }

    public void Reject(Guid approverId, string reason)
    {
        if (Status != LeaveRequestStatus.Submitted && Status != LeaveRequestStatus.AwaitingReview)
            throw new InvalidOperationException("Request cannot be rejected in its current state.");

        var currentStep = _approvalSteps.FirstOrDefault(x => x.Status == "Pending");
        currentStep?.Complete(approverId, "Rejected", reason);

        Status = LeaveRequestStatus.Rejected;
    }
}

public class ApprovalStep : Entity
{
    public Guid? ApproverId { get; private set; }
    public int StepOrder { get; private set; }
    public string Status { get; private set; } // Pending, Approved, Rejected
    public string? Comment { get; private set; }
    public DateTime? DecidedAt { get; private set; }

    private ApprovalStep() { }

    public ApprovalStep(int stepOrder)
    {
        StepOrder = stepOrder;
        Status = "Pending";
    }

    public void Complete(Guid approverId, string status, string? comment)
    {
        ApproverId = approverId;
        Status = status;
        Comment = comment;
        DecidedAt = DateTime.UtcNow;
    }
}
