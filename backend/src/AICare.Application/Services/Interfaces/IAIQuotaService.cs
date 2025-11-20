using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AIQuotas;

namespace AICare.Application.Services.Interfaces;

public interface IAIQuotaService
{
    Task<AIQuotaDto?> GetByIdAsync(Guid aiquotaid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<AIQuotaDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<AIQuotaDto> CreateAsync(CreateAIQuotaDto createDto, CancellationToken cancellationToken = default);
    Task<AIQuotaDto?> UpdateAsync(Guid aiquotaid, UpdateAIQuotaDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid aiquotaid, CancellationToken cancellationToken = default);
}
