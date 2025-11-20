using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class Workflow : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? Definition { get; private set; } // JSON workflow definition
    public string? InputSchema { get; private set; } // JSON schema for input
    public string? OutputSchema { get; private set; } // JSON schema for output
    public bool IsActive { get; private set; }

    private Workflow() : base() { }

    public static Workflow Create(
        string name,
        string description,
        string createdBy,
        string? definition = null,
        string? inputSchema = null,
        string? outputSchema = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workflow name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Workflow description is required", nameof(description));

        return new Workflow
        {
            Name = name,
            Description = description,
            Definition = definition,
            InputSchema = inputSchema,
            OutputSchema = outputSchema,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string name,
        string description,
        string? definition,
        string? inputSchema,
        string? outputSchema,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workflow name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Workflow description is required", nameof(description));

        Name = name;
        Description = description;
        Definition = definition;
        InputSchema = inputSchema;
        OutputSchema = outputSchema;
        SetUpdatedInfo(updatedBy);
    }

    public void Activate(string updatedBy)
    {
        IsActive = true;
        SetUpdatedInfo(updatedBy);
    }

    public void Deactivate(string updatedBy)
    {
        IsActive = false;
        SetUpdatedInfo(updatedBy);
    }
}
