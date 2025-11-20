using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AIProviders;

namespace AICare.Application.Services.Interfaces;

public interface IAIProviderService
{
    Task<AIProviderDto?> GetByIdAsync(Guid aiproviderid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<AIProviderDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<AIProviderDto> CreateAsync(CreateAIProviderDto createDto, CancellationToken cancellationToken = default);
    Task<AIProviderDto?> UpdateAsync(Guid aiproviderid, UpdateAIProviderDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid aiproviderid, CancellationToken cancellationToken = default);
}
