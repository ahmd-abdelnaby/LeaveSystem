using System;

namespace ELMS.Domain.Events;

public record LeaveRequestApprovedEvent(
    Guid RequestId,
    Guid EmployeeId,
    string LeaveType,
    decimal Amount);
