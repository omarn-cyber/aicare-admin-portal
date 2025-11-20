using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.WorkflowAssignments;

namespace AICare.Application.Services.Interfaces;

public interface IWorkflowAssignmentService
{
    Task<WorkflowAssignmentDto?> GetByIdAsync(Guid workflowassignmentid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<WorkflowAssignmentDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<WorkflowAssignmentDto> CreateAsync(CreateWorkflowAssignmentDto createDto, CancellationToken cancellationToken = default);
    Task<WorkflowAssignmentDto?> UpdateAsync(Guid workflowassignmentid, UpdateWorkflowAssignmentDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid workflowassignmentid, CancellationToken cancellationToken = default);
}
