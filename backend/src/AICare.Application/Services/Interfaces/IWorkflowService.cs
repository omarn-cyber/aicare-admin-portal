using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Workflows;

namespace AICare.Application.Services.Interfaces;

public interface IWorkflowService
{
    Task<WorkflowDto?> GetByIdAsync(Guid workflowid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<WorkflowDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<WorkflowDto> CreateAsync(CreateWorkflowDto createDto, CancellationToken cancellationToken = default);
    Task<WorkflowDto?> UpdateAsync(Guid workflowid, UpdateWorkflowDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid workflowid, CancellationToken cancellationToken = default);
}
