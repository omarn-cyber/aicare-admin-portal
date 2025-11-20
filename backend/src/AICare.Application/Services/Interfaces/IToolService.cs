using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Tools;

namespace AICare.Application.Services.Interfaces;

public interface IToolService
{
    Task<ToolDto?> GetByIdAsync(Guid toolid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<ToolDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<ToolDto> CreateAsync(CreateToolDto createDto, CancellationToken cancellationToken = default);
    Task<ToolDto?> UpdateAsync(Guid toolid, UpdateToolDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid toolid, CancellationToken cancellationToken = default);
}
