using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public string? PreferredLanguage { get; private set; }
    public string? TimeZone { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiresAt { get; private set; }

    // Navigation properties
    public virtual ICollection<UserRoleAssignment> RoleAssignments { get; private set; } = new HashSet<UserRoleAssignment>();

    private User() : base() { }

    public static User Create(
        string username,
        string email,
        string passwordHash,
        string createdBy,
        string? firstName = null,
        string? lastName = null)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required", nameof(username));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));

        return new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void UpdateProfile(
        string? email = null,
        string? firstName = null,
        string? lastName = null,
        string? phoneNumber = null,
        string? preferredLanguage = null,
        string? timeZone = null,
        string? updatedBy = null)
    {
        if (!string.IsNullOrWhiteSpace(email)) Email = email;
        if (firstName != null) FirstName = firstName;
        if (lastName != null) LastName = lastName;
        if (phoneNumber != null) PhoneNumber = phoneNumber;
        if (preferredLanguage != null) PreferredLanguage = preferredLanguage;
        if (timeZone != null) TimeZone = timeZone;

        if (updatedBy != null)
            SetUpdatedInfo(updatedBy);
    }

    public void ChangePassword(string newPasswordHash, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash is required", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        SetUpdatedInfo(updatedBy);
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void SetRefreshToken(string refreshToken, DateTime expiresAt)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiresAt = expiresAt;
    }

    public void ClearRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiresAt = null;
    }

    public bool IsRefreshTokenValid()
    {
        return !string.IsNullOrEmpty(RefreshToken)
            && RefreshTokenExpiresAt.HasValue
            && RefreshTokenExpiresAt.Value > DateTime.UtcNow;
    }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
