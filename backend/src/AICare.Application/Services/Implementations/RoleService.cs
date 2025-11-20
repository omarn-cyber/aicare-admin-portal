using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Roles;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class RoleService : IRoleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RoleService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<RoleDto?> GetByIdAsync(Guid roleid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid, cancellationToken);
        return entity == null ? null : _mapper.Map<RoleDto>(entity);
    }

    public async Task<PaginatedResponse<RoleDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Roles.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || (f.Description != null && f.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<RoleDto>>(paginatedItems);

        return new PaginatedResponse<RoleDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Role>(createDto);
        entity.RoleId = Guid.NewGuid();

        await _unitOfWork.Roles.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RoleDto>(entity);
    }

    public async Task<RoleDto?> UpdateAsync(Guid roleid, UpdateRoleDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.Name != null)
            entity.Name = updateDto.Name;
        if (updateDto.Description != null)
            entity.Description = updateDto.Description;
        if (updateDto.Permissions != null)
            entity.Permissions = updateDto.Permissions;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.Roles.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RoleDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid roleid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.Roles.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
