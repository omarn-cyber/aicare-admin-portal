using AICare.Domain.Common;
using AICare.Domain.Enums;
using System.Text.Json;

namespace AICare.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Permissions { get; private set; } = string.Empty;
    public RoleLevel Level { get; private set; }

    // Navigation properties
    public virtual ICollection<UserRoleAssignment> UserAssignments { get; private set; } = new HashSet<UserRoleAssignment>();

    private Role() : base() { }

    public static Role Create(
        string name,
        RoleLevel level,
        string[] permissions,
        string createdBy,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required", nameof(name));

        if (permissions == null || permissions.Length == 0)
            throw new ArgumentException("At least one permission is required", nameof(permissions));

        return new Role
        {
            Name = name,
            Level = level,
            Description = description,
            Permissions = JsonSerializer.Serialize(permissions),
            CreatedBy = createdBy
        };
    }

    public void UpdatePermissions(string[] permissions, string updatedBy)
    {
        if (permissions == null || permissions.Length == 0)
            throw new ArgumentException("At least one permission is required", nameof(permissions));

        Permissions = JsonSerializer.Serialize(permissions);
        SetUpdatedInfo(updatedBy);
    }

    public string[] GetPermissions()
        => JsonSerializer.Deserialize<string[]>(Permissions) ?? Array.Empty<string>();
}
