using System;
using System.Collections.Generic;
using ELMS.Domain.Aggregates;
using MediatR;

namespace ELMS.Application.Features.LeaveRequests.Queries;

public record LeaveRequestDto(
    Guid Id,
    Guid EmployeeId,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    decimal WorkingDaysCount,
    string Status,
    string? Remarks,
    List<ApprovalStepDto> ApprovalSteps,
    DateTime CreatedAt);

public record ApprovalStepDto(
    Guid Id,
    Guid? ApproverId,
    int StepOrder,
    string Status,
    string? Comment,
    DateTime? DecidedAt);

public record GetLeaveRequestByIdQuery(Guid Id) : IRequest<LeaveRequestDto>;
public record GetPendingLeaveRequestsQuery() : IRequest<List<LeaveRequestDto>>;
public record GetEmployeeLeaveRequestsQuery(Guid EmployeeId) : IRequest<List<LeaveRequestDto>>;
