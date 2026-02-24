using ELMS.Application.Common.Interfaces;
using ELMS.Domain.Aggregates;
using ELMS.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Commands;

public record SubmitLeaveRequestCommand(
    Guid EmployeeId,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    decimal WorkingDaysCount,
    string? Remarks) : IRequest<Guid>;

public class SubmitLeaveRequestCommandHandler : IRequestHandler<SubmitLeaveRequestCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public SubmitLeaveRequestCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(SubmitLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        // 1. Get Employee Account
        var account = await _context.EmployeeAccounts
            .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.LeaveType == request.LeaveType, cancellationToken);

        if (account == null)
            throw new Exception("Employee account not found.");

        // 2. Create Leave Request
        var period = new LeavePeriod(request.StartDate, request.EndDate, request.WorkingDaysCount);
        var leaveRequest = new LeaveRequest(request.EmployeeId, request.LeaveType, period, request.Remarks);

        // 3. Reserve Balance (Invariant check happens inside the Domain)
        account.Reserve(request.WorkingDaysCount, leaveRequest.Id);

        // 4. Submit Request
        leaveRequest.Submit();

        // 5. Persist
        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync(cancellationToken);

        return leaveRequest.Id;
    }
}
