using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Users;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UsersController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<UserDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Users.GetAllAsync();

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

        var dtos = _mapper.Map<List<UserDto>>(items);

        var response = new PaginatedResponse<UserDto>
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
    /// Get user by ID
    /// </summary>
    [HttpGet("{userid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid userid)
    {
        var entity = await _unitOfWork.Users.GetByExternalIdAsync(userid);

        if (entity == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var dto = _mapper.Map<UserDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new user
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto createDto)
    {
        var entity = _mapper.Map<User>(createDto);
        entity.UserId = Guid.NewGuid();

        await _unitOfWork.Users.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<UserDto>(entity);

        _logger.LogInformation("Created User with ID {Id}", entity.UserId);

        return CreatedAtAction(nameof(GetById), new { userid = entity.UserId }, dto);
    }

    /// <summary>
    /// Update existing user
    /// </summary>
    [HttpPut("{userid}")]
    public async Task<ActionResult<UserDto>> Update(
        Guid userid,
        [FromBody] UpdateUserDto updateDto)
    {
        var entity = await _unitOfWork.Users.GetByExternalIdAsync(userid);

        if (entity == null)
        {
            return NotFound(new { message = "User not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Users.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<UserDto>(entity);

        _logger.LogInformation("Updated User with ID {Id}", entity.UserId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete user
    /// </summary>
    [HttpDelete("{userid}")]
    public async Task<ActionResult> Delete(Guid userid)
    {
        var entity = await _unitOfWork.Users.GetByExternalIdAsync(userid);

        if (entity == null)
        {
            return NotFound(new { message = "User not found" });
        }

        _unitOfWork.Users.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted User with ID {Id}", userid);

        return NoContent();
    }
}
