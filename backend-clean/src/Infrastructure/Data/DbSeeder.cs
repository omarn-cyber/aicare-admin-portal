using AICare.Domain.Entities;
using AICare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AICare.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if data already exists
        if (await context.Facilities.AnyAsync())
            return;

        // Create default facilities
        var facilities = new[]
        {
            Facility.Create(
                "King Faisal Specialist Hospital",
                FacilityType.Hospital,
                "system",
                "Leading tertiary care hospital in Riyadh",
                "Riyadh, Saudi Arabia",
                "info@kfsh.med.sa",
                "+966-11-442-7777"
            ),
            Facility.Create(
                "Saudi German Hospital",
                FacilityType.Hospital,
                "system",
                "Multi-specialty hospital providing comprehensive healthcare",
                "Jeddah, Saudi Arabia",
                "contact@sgh.com.sa",
                "+966-12-650-9999"
            ),
            Facility.Create(
                "Al Noor Specialist Hospital",
                FacilityType.Hospital,
                "system",
                "Specialized medical center",
                "Makkah, Saudi Arabia",
                "info@alnoor.sa",
                "+966-12-557-5555"
            )
        };

        await context.Facilities.AddRangeAsync(facilities);
        await context.SaveChangesAsync();
    }
}
