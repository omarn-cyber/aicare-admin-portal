using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Facilities;

namespace AICare.Application.Services.Interfaces;

public interface IFacilityService
{
    Task<FacilityDto?> GetByIdAsync(Guid facilityId, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<FacilityDto>> GetAllAsync(int page, int pageSize, string? search = null, bool? isActive = null, CancellationToken cancellationToken = default);
    Task<FacilityDto> CreateAsync(CreateFacilityDto createDto, CancellationToken cancellationToken = default);
    Task<FacilityDto?> UpdateAsync(Guid facilityId, UpdateFacilityDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid facilityId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid facilityId, CancellationToken cancellationToken = default);
}
