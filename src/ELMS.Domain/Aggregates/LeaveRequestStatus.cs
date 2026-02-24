namespace ELMS.Domain.Aggregates;

public enum LeaveRequestStatus
{
    Draft,
    Submitted,
    AwaitingReview,
    Approved,
    Rejected,
    Cancelled
}
