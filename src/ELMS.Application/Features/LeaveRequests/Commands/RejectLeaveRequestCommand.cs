using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Commands;

public record RejectLeaveRequestCommand(
    Guid RequestId,
    Guid ApproverId,
    string Reason) : IRequest<Guid>;

public class RejectLeaveRequestCommandHandler : IRequestHandler<RejectLeaveRequestCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public RejectLeaveRequestCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(RejectLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(x => x.ApprovalSteps)
            .FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);

        if (leaveRequest == null)
            throw new KeyNotFoundException("Leave request not found.");

        leaveRequest.Reject(request.ApproverId, request.Reason);

        // Release the reserved balance if it was rejected
        var account = await _context.EmployeeAccounts
            .FirstOrDefaultAsync(x => x.EmployeeId == leaveRequest.EmployeeId && x.LeaveType == leaveRequest.LeaveType, cancellationToken);

        if (account != null)
        {
            account.Release(leaveRequest.Period.WorkingDaysCount, leaveRequest.Id);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return leaveRequest.Id;
    }
}
