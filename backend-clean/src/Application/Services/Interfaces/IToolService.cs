using AICare.Application.DTOs.Tool;

namespace AICare.Application.Services.Interfaces;

public interface IToolService
{
    Task<IEnumerable<ToolDto>> GetAllAsync();
    Task<ToolDto?> GetByIdAsync(int id);
    Task<ToolDto> CreateAsync(CreateToolDto dto, string createdBy);
    Task<ToolDto> UpdateAsync(int id, UpdateToolDto dto, string updatedBy);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id, string updatedBy);
    Task DeactivateAsync(int id, string updatedBy);
}
