using ELMS.Application.Features.LeaveAccounts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ELMS.WebAPI.Controllers;

/// <summary>
/// Controller for managing employee leave accounts.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmployeeAccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeAccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets a list of all employees with leave accounts.
    /// </summary>
    /// <returns>A list of employees.</returns>
    /// <response code="200">Returns the list of employees.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmployeeDto>>> GetEmployees()
    {
        var result = await _mediator.Send(new GetEmployeesQuery());
        return Ok(result);
    }

    /// <summary>
    /// Gets the current leave balance for an employee across all leave types.
    /// </summary>
    /// <param name="employeeId">The ID of the employee.</param>
    /// <returns>A list of leave balances.</returns>
    /// <response code="200">Returns the employee's leave balances.</response>
    /// <response code="404">If the employee account is not found.</response>
    [HttpGet("{employeeId}/balance")]
    [HttpGet("{employeeId}/all")]
    [ProducesResponseType(typeof(List<LeaveBalanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<LeaveBalanceDto>>> GetBalance(Guid employeeId)
    {
        var result = await _mediator.Send(new GetEmployeeBalanceQuery(employeeId));
        return Ok(result);
    }
}
