using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Roles;

namespace AICare.Application.Services.Interfaces;

public interface IRoleService
{
    Task<RoleDto?> GetByIdAsync(Guid roleid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<RoleDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<RoleDto> CreateAsync(CreateRoleDto createDto, CancellationToken cancellationToken = default);
    Task<RoleDto?> UpdateAsync(Guid roleid, UpdateRoleDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid roleid, CancellationToken cancellationToken = default);
}
