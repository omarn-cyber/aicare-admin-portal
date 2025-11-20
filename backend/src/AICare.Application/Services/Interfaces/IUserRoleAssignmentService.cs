using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.UserRoleAssignments;

namespace AICare.Application.Services.Interfaces;

public interface IUserRoleAssignmentService
{
    Task<UserRoleAssignmentDto?> GetByIdAsync(Guid userroleassignmentid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<UserRoleAssignmentDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<UserRoleAssignmentDto> CreateAsync(CreateUserRoleAssignmentDto createDto, CancellationToken cancellationToken = default);
    Task<UserRoleAssignmentDto?> UpdateAsync(Guid userroleassignmentid, UpdateUserRoleAssignmentDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid userroleassignmentid, CancellationToken cancellationToken = default);
}
