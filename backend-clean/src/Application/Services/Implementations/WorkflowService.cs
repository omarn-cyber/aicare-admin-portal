using AICare.Application.DTOs.Workflow;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AutoMapper;

namespace AICare.Application.Services.Implementations;

public class WorkflowService : IWorkflowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WorkflowService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WorkflowDto>> GetAllAsync()
    {
        var workflows = await _unitOfWork.Workflows.GetAllAsync();
        var activeWorkflows = workflows.Where(w => !w.IsDeleted);
        return _mapper.Map<IEnumerable<WorkflowDto>>(activeWorkflows);
    }

    public async Task<WorkflowDto?> GetByIdAsync(int id)
    {
        var workflow = await _unitOfWork.Workflows.GetByIdAsync(id);
        if (workflow == null || workflow.IsDeleted)
            return null;

        return _mapper.Map<WorkflowDto>(workflow);
    }

    public async Task<WorkflowDto> CreateAsync(CreateWorkflowDto dto, string createdBy)
    {
        var workflow = Workflow.Create(
            dto.Name,
            dto.Description,
            createdBy,
            dto.Definition,
            dto.InputSchema,
            dto.OutputSchema
        );

        await _unitOfWork.Workflows.AddAsync(workflow);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WorkflowDto>(workflow);
    }

    public async Task<WorkflowDto> UpdateAsync(int id, UpdateWorkflowDto dto, string updatedBy)
    {
        var workflow = await _unitOfWork.Workflows.GetByIdAsync(id);
        if (workflow == null || workflow.IsDeleted)
            throw new KeyNotFoundException($"Workflow with ID {id} not found");

        workflow.Update(
            dto.Name,
            dto.Description,
            dto.Definition,
            dto.InputSchema,
            dto.OutputSchema,
            updatedBy
        );

        await _unitOfWork.Workflows.UpdateAsync(workflow);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WorkflowDto>(workflow);
    }

    public async Task DeleteAsync(int id)
    {
        var workflow = await _unitOfWork.Workflows.GetByIdAsync(id);
        if (workflow == null || workflow.IsDeleted)
            throw new KeyNotFoundException($"Workflow with ID {id} not found");

        workflow.MarkAsDeleted("System");
        await _unitOfWork.Workflows.UpdateAsync(workflow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id, string updatedBy)
    {
        var workflow = await _unitOfWork.Workflows.GetByIdAsync(id);
        if (workflow == null || workflow.IsDeleted)
            throw new KeyNotFoundException($"Workflow with ID {id} not found");

        workflow.Activate(updatedBy);
        await _unitOfWork.Workflows.UpdateAsync(workflow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id, string updatedBy)
    {
        var workflow = await _unitOfWork.Workflows.GetByIdAsync(id);
        if (workflow == null || workflow.IsDeleted)
            throw new KeyNotFoundException($"Workflow with ID {id} not found");

        workflow.Deactivate(updatedBy);
        await _unitOfWork.Workflows.UpdateAsync(workflow);
        await _unitOfWork.SaveChangesAsync();
    }
}
