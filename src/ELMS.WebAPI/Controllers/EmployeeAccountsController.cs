using ELMS.Application.Features.LeaveAccounts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ELMS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeAccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeAccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets the current leave balance for an employee across all leave types.
    /// </summary>
    /// <param name="employeeId">The ID of the employee.</param>
    /// <returns>A list of leave balances.</returns>
    [HttpGet("{employeeId}/balance")]
    public async Task<ActionResult<List<LeaveBalanceDto>>> GetBalance(Guid employeeId)
    {
        var result = await _mediator.Send(new GetEmployeeBalanceQuery(employeeId));
        return Ok(result);
    }
}
