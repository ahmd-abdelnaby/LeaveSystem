using ELMS.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ELMS.Infrastructure.Persistence.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.OwnsOne(x => x.Period, p =>
        {
            p.Property(x => x.StartDate).HasColumnName("StartDate");
            p.Property(x => x.EndDate).HasColumnName("EndDate");
            p.Property(x => x.WorkingDaysCount)
                .HasColumnName("WorkingDaysCount")
                .HasColumnType("decimal(18,2)");
        });

        builder.HasMany(x => x.ApprovalSteps)
            .WithOne()
            .HasForeignKey("LeaveRequestId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class EmployeeAccountConfiguration : IEntityTypeConfiguration<EmployeeAccount>
{
    public void Configure(EntityTypeBuilder<EmployeeAccount> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.CurrentBalance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.ReservedBalance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Version)
            .IsRowVersion();

        builder.HasMany(x => x.LedgerEntries)
            .WithOne()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LeaveLedgerEntryConfiguration : IEntityTypeConfiguration<LeaveLedgerEntry>
{
    public void Configure(EntityTypeBuilder<LeaveLedgerEntry> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Amount)
            .HasColumnType("decimal(18,2)");
    }
}
