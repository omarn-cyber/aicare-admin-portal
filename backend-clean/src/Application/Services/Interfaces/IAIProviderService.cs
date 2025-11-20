using AICare.Application.DTOs.AIProvider;

namespace AICare.Application.Services.Interfaces;

public interface IAIProviderService
{
    Task<IEnumerable<AIProviderDto>> GetAllAsync();
    Task<AIProviderDto?> GetByIdAsync(int id);
    Task<AIProviderDto> CreateAsync(CreateAIProviderDto dto, string createdBy);
    Task<AIProviderDto> UpdateAsync(int id, UpdateAIProviderDto dto, string updatedBy);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id, string updatedBy);
    Task DeactivateAsync(int id, string updatedBy);
}
