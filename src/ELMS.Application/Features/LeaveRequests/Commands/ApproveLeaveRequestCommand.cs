using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Commands;

public record ApproveLeaveRequestCommand(
    Guid RequestId,
    Guid ApproverId,
    string? Comment) : IRequest;

public class ApproveLeaveRequestCommandHandler : IRequestHandler<ApproveLeaveRequestCommand>
{
    private readonly IApplicationDbContext _context;

    public ApproveLeaveRequestCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        // 1. Get the Request
        var leaveRequest = await _context.LeaveRequests
            .Include(x => x.ApprovalSteps)
            .FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);

        if (leaveRequest == null)
            throw new KeyNotFoundException("Leave request not found.");

        // 2. Perform Domain Approval logic
        leaveRequest.Approve(request.ApproverId, request.Comment);

        // 3. Handle Balance Commitment if Approved
        if (leaveRequest.Status == ELMS.Domain.Aggregates.LeaveRequestStatus.Approved)
        {
            var account = await _context.EmployeeAccounts
                .FirstOrDefaultAsync(x => x.EmployeeId == leaveRequest.EmployeeId && x.LeaveType == leaveRequest.LeaveType, cancellationToken);

            if (account == null)
                throw new Exception("Employee account not found.");

            account.Commit(leaveRequest.Period.WorkingDaysCount, leaveRequest.Id);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return leaveRequest.Id;
    }
}
