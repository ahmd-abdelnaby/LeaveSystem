using ELMS.Domain.Aggregates;
using ELMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ELMS.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.EmployeeAccounts.AnyAsync()) return;

        // Seed a Test Employee Account
        var testEmployeeId = Guid.Parse("A1B2C3D4-E5F6-4A7B-8C9D-E0F1A2B3C4D5");
        var account = new EmployeeAccount(testEmployeeId, "ANNUAL");
        
        // Add starting balance of 20 days
        account.Accrue(20, "Initial Allotment 2026");

        context.EmployeeAccounts.Add(account);
        await context.SaveChangesAsync();
    }
}
