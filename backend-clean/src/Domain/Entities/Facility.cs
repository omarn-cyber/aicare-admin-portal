using AICare.Domain.Common;
using AICare.Domain.Enums;

namespace AICare.Domain.Entities;

public class Facility : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Address { get; private set; }
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public bool IsActive { get; private set; }
    public FacilityType Type { get; private set; }
    public string? Settings { get; private set; }

    // Navigation properties
    public virtual ICollection<User> Users { get; private set; } = new HashSet<User>();
    public virtual ICollection<UserRoleAssignment> RoleAssignments { get; private set; } = new HashSet<UserRoleAssignment>();

    private Facility() : base() { }

    public static Facility Create(
        string name,
        FacilityType type,
        string createdBy,
        string? description = null,
        string? address = null,
        string? contactEmail = null,
        string? contactPhone = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Facility name is required", nameof(name));

        if (!string.IsNullOrEmpty(contactEmail) && !IsValidEmail(contactEmail))
            throw new ArgumentException("Invalid email format", nameof(contactEmail));

        return new Facility
        {
            Name = name,
            Type = type,
            Description = description,
            Address = address,
            ContactEmail = contactEmail,
            ContactPhone = contactPhone,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string? name = null,
        string? description = null,
        string? address = null,
        string? contactEmail = null,
        string? contactPhone = null,
        string? updatedBy = null)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name;
        if (description != null) Description = description;
        if (address != null) Address = address;
        if (contactEmail != null)
        {
            if (!IsValidEmail(contactEmail))
                throw new ArgumentException("Invalid email format", nameof(contactEmail));
            ContactEmail = contactEmail;
        }
        if (contactPhone != null) ContactPhone = contactPhone;

        if (updatedBy != null)
            SetUpdatedInfo(updatedBy);
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    private static bool IsValidEmail(string email)
        => System.Text.RegularExpressions.Regex.IsMatch(email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}
