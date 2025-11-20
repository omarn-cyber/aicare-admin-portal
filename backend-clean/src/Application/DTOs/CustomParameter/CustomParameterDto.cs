namespace AICare.Application.DTOs.CustomParameter;

public class CustomParameterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Location { get; set; } = "header"; // header, query, body
    public bool Required { get; set; }
    public string? Description { get; set; }
}

public class CreateCustomParameterDto
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Location { get; set; } = "header";
    public bool Required { get; set; }
    public string? Description { get; set; }
}

public class UpdateCustomParameterDto
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Location { get; set; } = "header";
    public bool Required { get; set; }
    public string? Description { get; set; }
}
