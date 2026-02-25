using System;
using System.Collections.Generic;
using MediatR;

namespace ELMS.Application.Features.LeaveAccounts.Queries;

public record EmployeeDto(Guid Id, string Name);

public record GetEmployeesQuery() : IRequest<List<EmployeeDto>>;
