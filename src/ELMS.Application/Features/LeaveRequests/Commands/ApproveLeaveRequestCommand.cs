using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Commands;

/// <summary>
/// Command to approve a pending leave request step.
/// </summary>
public record ApproveLeaveRequestCommand(
    Guid RequestId,
    Guid ApproverId,
    string? Comment) : IRequest<Guid>;

/// <summary>
/// Handler for the <see cref="ApproveLeaveRequestCommand"/>.
/// Manages the approval workflow and final balance commitment upon approval completion.
/// </summary>
public class ApproveLeaveRequestCommandHandler : IRequestHandler<ApproveLeaveRequestCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public ApproveLeaveRequestCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the approval of a leave request.
    /// </summary>
    /// <param name="request">The approval command details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unique identifier of the leave request being processed.</returns>
    /// <exception cref="KeyNotFoundException">Thrown if the leave request does not exist.</exception>
    /// <exception cref="Exception">Thrown if the associated employee account is missing during final commitment.</exception>
    public async Task<Guid> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        // 1. Retrieve the LeaveRequest aggregate along with its approval steps
        var leaveRequest = await _context.LeaveRequests
            .Include(x => x.ApprovalSteps)
            .FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);

        if (leaveRequest == null)
            throw new KeyNotFoundException("Leave request not found.");

        // 2. Delegate the business logic of approval to the Aggregate Root
        leaveRequest.Approve(request.ApproverId, request.Comment);

        // 3. Check if the entire workflow has reached the 'Approved' terminal state
        if (leaveRequest.Status == ELMS.Domain.Aggregates.LeaveRequestStatus.Approved)
        {
            // If fully approved, commit the previously reserved balance in the EmployeeAccount
            var account = await _context.EmployeeAccounts
                .FirstOrDefaultAsync(x => x.EmployeeId == leaveRequest.EmployeeId && x.LeaveType == leaveRequest.LeaveType, cancellationToken);

            if (account == null)
                throw new Exception("Employee account not found.");

            // Commitment logic: Deducts from balance and records an immutable ledger entry
            account.Commit(leaveRequest.Period.WorkingDaysCount, leaveRequest.Id);
        }

        // 4. Atomically persist state changes across all modified aggregates
        await _context.SaveChangesAsync(cancellationToken);

        return leaveRequest.Id;
    }
}
