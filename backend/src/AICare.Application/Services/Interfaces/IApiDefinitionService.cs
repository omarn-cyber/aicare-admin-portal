using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.ApiDefinitions;

namespace AICare.Application.Services.Interfaces;

public interface IApiDefinitionService
{
    Task<ApiDefinitionDto?> GetByIdAsync(Guid apidefinitionid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<ApiDefinitionDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<ApiDefinitionDto> CreateAsync(CreateApiDefinitionDto createDto, CancellationToken cancellationToken = default);
    Task<ApiDefinitionDto?> UpdateAsync(Guid apidefinitionid, UpdateApiDefinitionDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid apidefinitionid, CancellationToken cancellationToken = default);
}
