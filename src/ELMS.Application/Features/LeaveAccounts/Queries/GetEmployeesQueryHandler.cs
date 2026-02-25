using ELMS.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveAccounts.Queries;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, List<EmployeeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEmployeesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employeeIds = await _context.EmployeeAccounts
            .AsNoTracking()
            .Select(x => x.EmployeeId)
            .Distinct()
            .ToListAsync(cancellationToken);

        return employeeIds.Select(id => new EmployeeDto(id, $"Employee {id.ToString().Substring(0, 8)}")).ToList();
    }
}
