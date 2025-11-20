using AICare.Application.DTOs.Facilities;

namespace AICare.Application.Services.Interfaces;

public interface IFacilityService
{
    Task<IEnumerable<FacilityDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FacilityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FacilityDto> CreateAsync(CreateFacilityDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<FacilityDto?> UpdateAsync(Guid id, UpdateFacilityDto dto, string updatedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default);
    Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
