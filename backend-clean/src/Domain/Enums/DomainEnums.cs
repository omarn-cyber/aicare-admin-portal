namespace AICare.Domain.Enums;

public enum FacilityType
{
    Hospital,
    Clinic,
    Laboratory,
    Pharmacy,
    ResearchCenter,
    Other
}

public enum RoleLevel
{
    SuperAdmin = 0,
    FacilityAdmin = 10,
    Manager = 20,
    User = 30,
    ReadOnly = 40
}

public enum HttpMethod
{
    GET,
    POST,
    PUT,
    PATCH,
    DELETE
}

public enum AuthType
{
    None,
    ApiKey,
    Bearer,
    Basic,
    OAuth2
}

public enum QuotaType
{
    Daily,
    Weekly,
    Monthly,
    Yearly
}

public enum AuditActionType
{
    Create,
    Update,
    Delete,
    Login,
    Logout,
    Export,
    Import,
    Other
}
