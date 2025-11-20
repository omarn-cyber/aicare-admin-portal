using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.TokenUsageLogs;

namespace AICare.Application.Services.Interfaces;

public interface ITokenUsageLogService
{
    Task<TokenUsageLogDto?> GetByIdAsync(Guid tokenusagelogid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<TokenUsageLogDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<TokenUsageLogDto> CreateAsync(CreateTokenUsageLogDto createDto, CancellationToken cancellationToken = default);
    Task<TokenUsageLogDto?> UpdateAsync(Guid tokenusagelogid, UpdateTokenUsageLogDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tokenusagelogid, CancellationToken cancellationToken = default);
}
