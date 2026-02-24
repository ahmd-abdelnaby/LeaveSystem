using System;

namespace ELMS.Application.Features.LeaveAccounts.Queries;

public record LeaveBalanceDto(
    string LeaveType,
    decimal TotalBalance,
    decimal ReservedBalance,
    decimal AvailableBalance);

public record GetEmployeeBalanceQuery(Guid EmployeeId) : MediatR.IRequest<List<LeaveBalanceDto>>;
