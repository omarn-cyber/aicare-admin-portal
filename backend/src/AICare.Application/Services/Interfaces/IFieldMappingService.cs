using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.FieldMappings;

namespace AICare.Application.Services.Interfaces;

public interface IFieldMappingService
{
    Task<FieldMappingDto?> GetByIdAsync(Guid fieldmappingid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<FieldMappingDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<FieldMappingDto> CreateAsync(CreateFieldMappingDto createDto, CancellationToken cancellationToken = default);
    Task<FieldMappingDto?> UpdateAsync(Guid fieldmappingid, UpdateFieldMappingDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid fieldmappingid, CancellationToken cancellationToken = default);
}
