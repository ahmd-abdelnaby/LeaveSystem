using ELMS.Application.Features.LeaveRequests.Commands;
using ELMS.Application.Features.LeaveRequests.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ELMS.WebAPI.Controllers;

/// <summary>
/// Controller for managing leave requests.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets a leave request by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetLeaveRequestByIdQuery(id));
        return result != null ? Ok(result) : NotFound();
    }

    /// <summary>
    /// Gets all pending leave requests for review.
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPending()
    {
        var result = await _mediator.Send(new GetPendingLeaveRequestsQuery());
        return Ok(result);
    }

    /// <summary>
    /// Gets all leave requests for a specific employee.
    /// </summary>
    [HttpGet("employee/{employeeId}")]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEmployee(Guid employeeId)
    {
        var result = await _mediator.Send(new GetEmployeeLeaveRequestsQuery(employeeId));
        return Ok(result);
    }

    /// <summary>
    /// Submit a new leave request.
    /// </summary>
    /// <param name="command">The leave request details.</param>
    /// <returns>The ID of the created leave request.</returns>
    /// <response code="201">Returns the ID of the newly created leave request.</response>
    /// <response code="400">If the request is invalid or there is insufficient balance.</response>
    [HttpPost]
    [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Submit([FromBody] SubmitLeaveRequestCommand command)
    {
        var requestId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = requestId }, requestId);
    }

    /// <summary>
    /// Approve a pending leave request.
    /// </summary>
    /// <param name="id">The ID of the leave request.</param>
    /// <param name="command">The approval command details.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">If the request was approved successfully.</response>
    /// <response code="400">If the request ID mismatch or request cannot be approved.</response>
    /// <response code="404">If the leave request is not found.</response>
    [HttpPost("{id}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveLeaveRequestCommand command)
    {
        if (id != command.RequestId)
        {
            return BadRequest(new { error = "Request ID mismatch." });
        }

        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Reject a pending leave request.
    /// </summary>
    [HttpPost("{id}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectLeaveRequestCommand command)
    {
        if (id != command.RequestId)
        {
            return BadRequest(new { error = "Request ID mismatch." });
        }

        await _mediator.Send(command);
        return NoContent();
    }
}
