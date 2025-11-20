using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Tools;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class ToolService : IToolService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ToolService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ToolDto?> GetByIdAsync(Guid toolid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid, cancellationToken);
        return entity == null ? null : _mapper.Map<ToolDto>(entity);
    }

    public async Task<PaginatedResponse<ToolDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Tools.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || (f.Description != null && f.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<ToolDto>>(paginatedItems);

        return new PaginatedResponse<ToolDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ToolDto> CreateAsync(CreateToolDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Tool>(createDto);
        entity.ToolId = Guid.NewGuid();

        await _unitOfWork.Tools.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ToolDto>(entity);
    }

    public async Task<ToolDto?> UpdateAsync(Guid toolid, UpdateToolDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.Name != null)
            entity.Name = updateDto.Name;
        if (updateDto.Description != null)
            entity.Description = updateDto.Description;
        if (updateDto.FunctionSchema != null)
            entity.Config = updateDto.FunctionSchema;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.Tools.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ToolDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid toolid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.Tools.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
