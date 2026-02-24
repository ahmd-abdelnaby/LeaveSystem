using System;
using System.Collections.Generic;
using ELMS.Domain.Common;

namespace ELMS.Domain.ValueObjects;

public class LeavePeriod : ValueObject
{
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public decimal WorkingDaysCount { get; }

    private LeavePeriod() { }

    public LeavePeriod(DateTime startDate, DateTime endDate, decimal workingDaysCount)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date cannot be after end date.");

        if (workingDaysCount <= 0)
            throw new ArgumentException("Working days count must be greater than zero.");

        StartDate = startDate.Date;
        EndDate = endDate.Date;
        WorkingDaysCount = workingDaysCount;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartDate;
        yield return EndDate;
        yield return WorkingDaysCount;
    }
}
