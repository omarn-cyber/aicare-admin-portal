using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.IntegrationProfiles;

namespace AICare.Application.Services.Interfaces;

public interface IIntegrationProfileService
{
    Task<IntegrationProfileDto?> GetByIdAsync(Guid integrationprofileid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<IntegrationProfileDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<IntegrationProfileDto> CreateAsync(CreateIntegrationProfileDto createDto, CancellationToken cancellationToken = default);
    Task<IntegrationProfileDto?> UpdateAsync(Guid integrationprofileid, UpdateIntegrationProfileDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid integrationprofileid, CancellationToken cancellationToken = default);
}
