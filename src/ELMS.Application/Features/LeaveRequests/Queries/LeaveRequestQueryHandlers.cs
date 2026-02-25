using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveRequests.Queries;

public class LeaveRequestQueryHandlers : 
    IRequestHandler<GetLeaveRequestByIdQuery, LeaveRequestDto>,
    IRequestHandler<GetPendingLeaveRequestsQuery, List<LeaveRequestDto>>,
    IRequestHandler<GetEmployeeLeaveRequestsQuery, List<LeaveRequestDto>>
{
    private readonly IApplicationDbContext _context;

    public LeaveRequestQueryHandlers(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveRequestDto> Handle(GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var lr = await _context.LeaveRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (lr == null) return null!;

        return MapToDto(lr);
    }

    public async Task<List<LeaveRequestDto>> Handle(GetPendingLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var requests = await _context.LeaveRequests
            .AsNoTracking()
            .Where(x => x.Status == Domain.Aggregates.LeaveRequestStatus.Submitted || x.Status == Domain.Aggregates.LeaveRequestStatus.AwaitingReview)
            .OrderByDescending(x => x.Id) // Should probably have a CreatedAt
            .ToListAsync(cancellationToken);

        return requests.Select(MapToDto).ToList();
    }

    public async Task<List<LeaveRequestDto>> Handle(GetEmployeeLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var requests = await _context.LeaveRequests
            .AsNoTracking()
            .Where(x => x.EmployeeId == request.EmployeeId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return requests.Select(MapToDto).ToList();
    }

    private static LeaveRequestDto MapToDto(Domain.Aggregates.LeaveRequest lr)
    {
        return new LeaveRequestDto(
            lr.Id,
            lr.EmployeeId,
            lr.LeaveType,
            lr.Period.StartDate,
            lr.Period.EndDate,
            lr.Period.WorkingDaysCount,
            lr.Status.ToString(),
            lr.Remarks,
            lr.ApprovalSteps.Select(s => new ApprovalStepDto(
                s.Id,
                s.ApproverId,
                s.StepOrder,
                s.Status,
                s.Comment,
                s.DecidedAt)).ToList(),
            DateTime.MinValue // Need to add CreatedAt to BaseEntity if possible, otherwise use Id if it's sequential or just default
        );
    }
}
