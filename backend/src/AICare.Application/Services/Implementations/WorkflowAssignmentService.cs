using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.WorkflowAssignments;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class WorkflowAssignmentService : IWorkflowAssignmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WorkflowAssignmentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<WorkflowAssignmentDto?> GetByIdAsync(Guid workflowassignmentid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(workflowassignmentid, cancellationToken);
        return entity == null ? null : _mapper.Map<WorkflowAssignmentDto>(entity);
    }

    public async Task<PaginatedResponse<WorkflowAssignmentDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.WorkflowAssignments.GetAllAsync(cancellationToken);


        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<WorkflowAssignmentDto>>(paginatedItems);

        return new PaginatedResponse<WorkflowAssignmentDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<WorkflowAssignmentDto> CreateAsync(CreateWorkflowAssignmentDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<WorkflowAssignment>(createDto);
        entity.WorkflowAssignmentId = Guid.NewGuid();

        await _unitOfWork.WorkflowAssignments.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<WorkflowAssignmentDto>(entity);
    }

    public async Task<WorkflowAssignmentDto?> UpdateAsync(Guid workflowassignmentid, UpdateWorkflowAssignmentDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(workflowassignmentid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.AssignmentId.HasValue)
            entity.AssignmentId = updateDto.AssignmentId.Value;
        if (updateDto.WorkflowId != null)
            entity.WorkflowId = updateDto.WorkflowId;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;
        if (updateDto.AssignedAt.HasValue)
            entity.AssignedAt = updateDto.AssignedAt.Value;

        _unitOfWork.WorkflowAssignments.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<WorkflowAssignmentDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid workflowassignmentid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(workflowassignmentid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.WorkflowAssignments.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
