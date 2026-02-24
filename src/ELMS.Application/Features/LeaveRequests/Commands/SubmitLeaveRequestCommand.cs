using ELMS.Application.Common.Interfaces;
using ELMS.Domain.Aggregates;
using ELMS.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Commands;

/// <summary>
/// Command to submit a new leave request.
/// </summary>
public record SubmitLeaveRequestCommand(
    Guid EmployeeId,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    decimal WorkingDaysCount,
    string? Remarks) : IRequest<Guid>;

/// <summary>
/// Handler for the <see cref="SubmitLeaveRequestCommand"/>.
/// Orchestrates the process of validating balance, reserving it, and creating the leave request.
/// </summary>
public class SubmitLeaveRequestCommandHandler : IRequestHandler<SubmitLeaveRequestCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public SubmitLeaveRequestCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Handles the leave request submission process.
    /// </summary>
    /// <param name="request">The submission command details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unique identifier of the created leave request.</returns>
    /// <exception cref="Exception">Thrown when the employee account is not found.</exception>
    public async Task<Guid> Handle(SubmitLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        // 1. Get Employee Account to verify balance availability
        var account = await _context.EmployeeAccounts
            .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.LeaveType == request.LeaveType, cancellationToken);

        if (account == null)
            throw new Exception("Employee account not found.");

        // 2. Encapsulate the leave duration in a Value Object
        var period = new LeavePeriod(request.StartDate, request.EndDate, request.WorkingDaysCount);
        
        // 3. Instantiate the LeaveRequest Aggregate Root
        var leaveRequest = new LeaveRequest(request.EmployeeId, request.LeaveType, period, request.Remarks);

        // 4. Reserve Balance in the EmployeeAccount aggregate (Atomic check for insufficient funds)
        account.Reserve(request.WorkingDaysCount, leaveRequest.Id);

        // 5. Transition LeaveRequest to Submitted state
        leaveRequest.Submit();

        // 6. Persist changes across both aggregates within a single transaction boundary
        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync(cancellationToken);

        return leaveRequest.Id;
    }
}
