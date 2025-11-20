using AICare.Application.DTOs.Workflow;

namespace AICare.Application.Services.Interfaces;

public interface IWorkflowService
{
    Task<IEnumerable<WorkflowDto>> GetAllAsync();
    Task<WorkflowDto?> GetByIdAsync(int id);
    Task<WorkflowDto> CreateAsync(CreateWorkflowDto dto, string createdBy);
    Task<WorkflowDto> UpdateAsync(int id, UpdateWorkflowDto dto, string updatedBy);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id, string updatedBy);
    Task DeactivateAsync(int id, string updatedBy);
}
