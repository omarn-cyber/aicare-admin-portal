using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.IntegrationLogs;

namespace AICare.Application.Services.Interfaces;

public interface IIntegrationLogService
{
    Task<IntegrationLogDto?> GetByIdAsync(Guid integrationlogid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<IntegrationLogDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<IntegrationLogDto> CreateAsync(CreateIntegrationLogDto createDto, CancellationToken cancellationToken = default);
    Task<IntegrationLogDto?> UpdateAsync(Guid integrationlogid, UpdateIntegrationLogDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid integrationlogid, CancellationToken cancellationToken = default);
}
