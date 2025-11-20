using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Roles;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<RolesController> _logger;

    public RolesController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<RolesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all roles with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<RoleDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Roles.GetAllAsync();

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Implement search logic based on entity properties
            // This is a placeholder - customize per entity
            entities = entities.Where(e => e.ToString()!.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = entities.Count();
        var items = entities
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<RoleDto>>(items);

        var response = new PaginatedResponse<RoleDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        return Ok(response);
    }

    /// <summary>
    /// Get role by ID
    /// </summary>
    [HttpGet("{roleid}")]
    public async Task<ActionResult<RoleDto>> GetById(Guid roleid)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid);

        if (entity == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        var dto = _mapper.Map<RoleDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new role
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<RoleDto>> Create([FromBody] CreateRoleDto createDto)
    {
        var entity = _mapper.Map<Role>(createDto);
        entity.RoleId = Guid.NewGuid();

        await _unitOfWork.Roles.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<RoleDto>(entity);

        _logger.LogInformation("Created Role with ID {Id}", entity.RoleId);

        return CreatedAtAction(nameof(GetById), new { roleid = entity.RoleId }, dto);
    }

    /// <summary>
    /// Update existing role
    /// </summary>
    [HttpPut("{roleid}")]
    public async Task<ActionResult<RoleDto>> Update(
        Guid roleid,
        [FromBody] UpdateRoleDto updateDto)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid);

        if (entity == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Roles.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<RoleDto>(entity);

        _logger.LogInformation("Updated Role with ID {Id}", entity.RoleId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete role
    /// </summary>
    [HttpDelete("{roleid}")]
    public async Task<ActionResult> Delete(Guid roleid)
    {
        var entity = await _unitOfWork.Roles.GetByExternalIdAsync(roleid);

        if (entity == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        _unitOfWork.Roles.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted Role with ID {Id}", roleid);

        return NoContent();
    }
}
