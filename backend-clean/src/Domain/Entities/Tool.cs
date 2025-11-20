using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class Tool : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ToolType { get; private set; } = string.Empty; // API, Function, Database, etc.
    public string? InputSchema { get; private set; } // JSON schema for input
    public string? OutputSchema { get; private set; } // JSON schema for output
    public string? Configuration { get; private set; } // JSON for tool-specific config
    public bool IsActive { get; private set; }

    private Tool() : base() { }

    public static Tool Create(
        string name,
        string description,
        string toolType,
        string createdBy,
        string? inputSchema = null,
        string? outputSchema = null,
        string? configuration = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tool name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Tool description is required", nameof(description));

        if (string.IsNullOrWhiteSpace(toolType))
            throw new ArgumentException("Tool type is required", nameof(toolType));

        return new Tool
        {
            Name = name,
            Description = description,
            ToolType = toolType,
            InputSchema = inputSchema,
            OutputSchema = outputSchema,
            Configuration = configuration,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string name,
        string description,
        string? inputSchema,
        string? outputSchema,
        string? configuration,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tool name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Tool description is required", nameof(description));

        Name = name;
        Description = description;
        InputSchema = inputSchema;
        OutputSchema = outputSchema;
        Configuration = configuration;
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
