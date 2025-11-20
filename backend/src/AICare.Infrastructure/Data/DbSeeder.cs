using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace AICare.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if data already exists
        if (await context.Users.AnyAsync())
        {
            return; // Database already seeded
        }

        // 1. Create default facility
        var defaultFacility = new Facility
        {
            FacilityId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "AI-Care Global HQ",
            Location = "San Francisco, CA",
            ContactEmail = "admin@aicare.global",
            ContactPhone = "+1-555-0100",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Facilities.Add(defaultFacility);
        await context.SaveChangesAsync();

        // 2. Create admin user
        var adminUser = new User
        {
            UserId = Guid.Parse("99999999-9999-9999-9999-999999999999"),
            Username = "admin",
            Email = "admin@aicare.global",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FullName = "System Administrator",
            FacilityId = defaultFacility.FacilityId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(adminUser);
        await context.SaveChangesAsync();

        // 3. Create default roles
        var adminRole = new Role
        {
            RoleId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Global Admin",
            Description = "Full system access",
            Permissions = "all",
            CreatedAt = DateTime.UtcNow
        };

        var facilityAdminRole = new Role
        {
            RoleId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Facility Admin",
            Description = "Facility-level administration",
            Permissions = "facility:*",
            CreatedAt = DateTime.UtcNow
        };

        var userRole = new Role
        {
            RoleId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "User",
            Description = "Standard user access",
            Permissions = "read,execute",
            CreatedAt = DateTime.UtcNow
        };

        context.Roles.AddRange(adminRole, facilityAdminRole, userRole);
        await context.SaveChangesAsync();

        // 4. Assign admin role to admin user
        var adminRoleAssignment = new UserRoleAssignment
        {
            AssignmentId = Guid.NewGuid(),
            UserId = adminUser.UserId,
            RoleId = adminRole.RoleId,
            AssignedAt = DateTime.UtcNow
        };
        context.UserRoleAssignments.Add(adminRoleAssignment);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Database seeded successfully!");
        Console.WriteLine($"   - Default Facility: {defaultFacility.Name}");
        Console.WriteLine($"   - Admin User: {adminUser.Username} / Admin@123");
        Console.WriteLine($"   - Roles: {context.Roles.Count()} created");
    }
}
