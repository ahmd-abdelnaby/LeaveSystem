using System;

namespace ELMS.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public class InsufficientBalanceException : DomainException
{
    public InsufficientBalanceException() : base("Insufficient leave balance for this request.") { }
}

public class OverlappingLeaveException : DomainException
{
    public OverlappingLeaveException() : base("This request overlaps with an existing leave request.") { }
}
