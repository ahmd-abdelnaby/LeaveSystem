using FluentValidation;
using System;

namespace ELMS.Application.Features.LeaveRequests.Commands;

public class SubmitLeaveRequestCommandValidator : AbstractValidator<SubmitLeaveRequestCommand>
{
    public SubmitLeaveRequestCommandValidator()
    {
        RuleFor(v => v.EmployeeId)
            .NotEmpty();

        RuleFor(v => v.LeaveType)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(v => v.StartDate)
            .NotEmpty()
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("Start date cannot be in the past.");

        RuleFor(v => v.EndDate)
            .NotEmpty()
            .GreaterThanOrEqualTo(v => v.StartDate)
            .WithMessage("End date must be after or equal to start date.");

        RuleFor(v => v.WorkingDaysCount)
            .GreaterThan(0)
            .WithMessage("Working days count must be greater than zero.");
    }
}
