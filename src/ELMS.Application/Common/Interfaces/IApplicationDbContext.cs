using ELMS.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace ELMS.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<LeaveRequest> LeaveRequests { get; }
    DbSet<EmployeeAccount> EmployeeAccounts { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
