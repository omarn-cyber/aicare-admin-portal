using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Workflows;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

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

    public async Task<WorkflowDto?> GetByIdAsync(Guid workflowid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid, cancellationToken);
        return entity == null ? null : _mapper.Map<WorkflowDto>(entity);
    }

    public async Task<PaginatedResponse<WorkflowDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Workflows.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || (f.Description != null && f.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<WorkflowDto>>(paginatedItems);

        return new PaginatedResponse<WorkflowDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<WorkflowDto> CreateAsync(CreateWorkflowDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Workflow>(createDto);
        entity.WorkflowId = Guid.NewGuid();

        await _unitOfWork.Workflows.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<WorkflowDto>(entity);
    }

    public async Task<WorkflowDto?> UpdateAsync(Guid workflowid, UpdateWorkflowDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.Name != null)
            entity.Name = updateDto.Name;
        if (updateDto.Description != null)
            entity.Description = updateDto.Description;
        if (updateDto.Steps != null)
            entity.Description = updateDto.Steps;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.Workflows.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<WorkflowDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid workflowid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.Workflows.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
