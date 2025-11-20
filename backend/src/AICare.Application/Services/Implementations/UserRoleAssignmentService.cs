using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.UserRoleAssignments;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class UserRoleAssignmentService : IUserRoleAssignmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserRoleAssignmentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserRoleAssignmentDto?> GetByIdAsync(Guid userroleassignmentid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(userroleassignmentid, cancellationToken);
        return entity == null ? null : _mapper.Map<UserRoleAssignmentDto>(entity);
    }

    public async Task<PaginatedResponse<UserRoleAssignmentDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.UserRoleAssignments.GetAllAsync(cancellationToken);


        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<UserRoleAssignmentDto>>(paginatedItems);

        return new PaginatedResponse<UserRoleAssignmentDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<UserRoleAssignmentDto> CreateAsync(CreateUserRoleAssignmentDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<UserRoleAssignment>(createDto);
        entity.UserRoleAssignmentId = Guid.NewGuid();

        await _unitOfWork.UserRoleAssignments.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserRoleAssignmentDto>(entity);
    }

    public async Task<UserRoleAssignmentDto?> UpdateAsync(Guid userroleassignmentid, UpdateUserRoleAssignmentDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(userroleassignmentid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.AssignmentId.HasValue)
            entity.AssignmentId = updateDto.AssignmentId.Value;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.RoleId != null)
            entity.RoleId = updateDto.RoleId;
        if (updateDto.AssignedAt.HasValue)
            entity.AssignedAt = updateDto.AssignedAt.Value;
        if (updateDto.AssignedBy.HasValue)
            entity.AssignedBy = updateDto.AssignedBy.Value;

        _unitOfWork.UserRoleAssignments.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserRoleAssignmentDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid userroleassignmentid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(userroleassignmentid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.UserRoleAssignments.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
