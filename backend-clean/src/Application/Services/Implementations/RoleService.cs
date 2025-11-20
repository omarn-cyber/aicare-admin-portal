using AICare.Application.DTOs.Roles;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Enums;
using AICare.Domain.Interfaces;
using AutoMapper;
using System.Text.Json;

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

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        var roles = await _unitOfWork.Roles.GetAllAsync();
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        return role == null ? null : _mapper.Map<RoleDto>(role);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        // Parse permissions JSON string to array
        string[] permissions;
        try
        {
            permissions = JsonSerializer.Deserialize<string[]>(dto.Permissions) ?? Array.Empty<string>();
        }
        catch
        {
            permissions = Array.Empty<string>();
        }

        var role = Role.Create(
            dto.Name,
            RoleLevel.FacilityAdmin, // Default to Facility Admin level
            permissions,
            "system", // TODO: Get from current user context
            dto.Description
        );

        await _unitOfWork.Roles.AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<RoleDto>(role);
    }

    public async Task<RoleDto?> UpdateAsync(int id, UpdateRoleDto dto)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        if (role == null) return null;

        // Update permissions if provided
        if (!string.IsNullOrEmpty(dto.Permissions))
        {
            string[] permissions;
            try
            {
                permissions = JsonSerializer.Deserialize<string[]>(dto.Permissions) ?? Array.Empty<string>();
            }
            catch
            {
                permissions = Array.Empty<string>();
            }

            role.UpdatePermissions(permissions, "system"); // TODO: Get from current user context
        }

        // Note: Name, Description, and IsActive cannot be updated directly
        // The Role entity doesn't expose these methods
        // If needed, add them to the Role entity

        await _unitOfWork.Roles.UpdateAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<RoleDto>(role);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        if (role == null) return false;

        // Soft delete by marking IsDeleted = true
        role.MarkAsDeleted("system"); // TODO: Get from current user context
        await _unitOfWork.Roles.UpdateAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
