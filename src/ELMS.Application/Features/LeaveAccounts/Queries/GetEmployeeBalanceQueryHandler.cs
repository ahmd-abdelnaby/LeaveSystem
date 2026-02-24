using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveAccounts.Queries;

public class GetEmployeeBalanceQueryHandler : IRequestHandler<GetEmployeeBalanceQuery, List<LeaveBalanceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEmployeeBalanceQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveBalanceDto>> Handle(GetEmployeeBalanceQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.EmployeeAccounts
            .AsNoTracking()
            .Where(x => x.EmployeeId == request.EmployeeId)
            .Select(x => new LeaveBalanceDto(
                x.LeaveType,
                x.CurrentBalance,
                x.ReservedBalance,
                x.CurrentBalance - x.ReservedBalance))
            .ToListAsync(cancellationToken);

        return accounts;
    }
}
