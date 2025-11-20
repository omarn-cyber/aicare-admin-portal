using AICare.Application.DTOs.Prompt;

namespace AICare.Application.Services.Interfaces;

public interface IPromptService
{
    Task<IEnumerable<PromptDto>> GetAllAsync();
    Task<PromptDto?> GetByIdAsync(int id);
    Task<PromptDto> CreateAsync(CreatePromptDto dto, string createdBy);
    Task<PromptDto> UpdateAsync(int id, UpdatePromptDto dto, string updatedBy);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id, string updatedBy);
    Task DeactivateAsync(int id, string updatedBy);
}
