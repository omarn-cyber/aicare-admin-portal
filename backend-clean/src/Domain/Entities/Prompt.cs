using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class Prompt : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string PromptText { get; private set; } = string.Empty;
    public string? Variables { get; private set; } // JSON array of variable names
    public string? Metadata { get; private set; } // JSON for additional metadata
    public bool IsActive { get; private set; }

    private Prompt() : base() { }

    public static Prompt Create(
        string name,
        string description,
        string promptText,
        string createdBy,
        string? variables = null,
        string? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Prompt name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Prompt description is required", nameof(description));

        if (string.IsNullOrWhiteSpace(promptText))
            throw new ArgumentException("Prompt text is required", nameof(promptText));

        return new Prompt
        {
            Name = name,
            Description = description,
            PromptText = promptText,
            Variables = variables,
            Metadata = metadata,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string name,
        string description,
        string promptText,
        string? variables,
        string? metadata,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Prompt name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Prompt description is required", nameof(description));

        if (string.IsNullOrWhiteSpace(promptText))
            throw new ArgumentException("Prompt text is required", nameof(promptText));

        Name = name;
        Description = description;
        PromptText = promptText;
        Variables = variables;
        Metadata = metadata;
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
