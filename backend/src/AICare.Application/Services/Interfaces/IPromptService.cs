using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Prompts;

namespace AICare.Application.Services.Interfaces;

public interface IPromptService
{
    Task<PromptDto?> GetByIdAsync(Guid promptid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<PromptDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<PromptDto> CreateAsync(CreatePromptDto createDto, CancellationToken cancellationToken = default);
    Task<PromptDto?> UpdateAsync(Guid promptid, UpdatePromptDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid promptid, CancellationToken cancellationToken = default);
}
