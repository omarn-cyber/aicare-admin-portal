using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class UserRoleAssignment : BaseEntity
{
    public int UserId { get; private set; }
    public int RoleId { get; private set; }
    public int FacilityId { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    // Navigation properties
    public virtual User? User { get; private set; }
    public virtual Role? Role { get; private set; }
    public virtual Facility? Facility { get; private set; }

    private UserRoleAssignment() : base() { }

    public static UserRoleAssignment Create(
        int userId,
        int roleId,
        int facilityId,
        string createdBy,
        DateTime? expiresAt = null)
    {
        if (expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow)
            throw new ArgumentException("Expiration date must be in the future", nameof(expiresAt));

        return new UserRoleAssignment
        {
            UserId = userId,
            RoleId = roleId,
            FacilityId = facilityId,
            ExpiresAt = expiresAt,
            CreatedBy = createdBy
        };
    }

    public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    public void ExtendExpiration(DateTime newExpiresAt, string updatedBy)
    {
        if (newExpiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Expiration date must be in the future", nameof(newExpiresAt));

        ExpiresAt = newExpiresAt;
        SetUpdatedInfo(updatedBy);
    }
}
