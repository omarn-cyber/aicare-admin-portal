using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class CustomParameter : BaseEntity
{
    public int UILConnectorId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string Location { get; private set; } = "header"; // header, query, body
    public bool Required { get; private set; }
    public string? Description { get; private set; }
    
    // Navigation property
    public UILConnector UILConnector { get; private set; } = null!;

    private CustomParameter() : base() { }

    public static CustomParameter Create(
        int uilConnectorId,
        string name,
        string value,
        string location,
        bool required,
        string? description,
        string createdBy)
    {
        var parameter = new CustomParameter
        {
            UILConnectorId = uilConnectorId,
            Name = name,
            Value = value,
            Location = location,
            Required = required,
            Description = description
        };
        
        parameter.SetCreatedInfo(createdBy);
        return parameter;
    }

    public void Update(
        string name,
        string value,
        string location,
        bool required,
        string? description,
        string updatedBy)
    {
        Name = name;
        Value = value;
        Location = location;
        Required = required;
        Description = description;
        SetUpdatedInfo(updatedBy);
    }
}
