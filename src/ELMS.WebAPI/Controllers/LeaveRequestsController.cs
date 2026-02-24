using ELMS.Application.Features.LeaveRequests.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ELMS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitLeaveRequestCommand command)
    {
        var requestId = await _mediator.Send(command);
        return CreatedAtAction(nameof(Submit), new { id = requestId }, requestId);
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveLeaveRequestCommand command)
    {
        if (id != command.RequestId)
        {
            return BadRequest(new { error = "Request ID mismatch." });
        }

        await _mediator.Send(command);
        return NoContent();
    }
}
