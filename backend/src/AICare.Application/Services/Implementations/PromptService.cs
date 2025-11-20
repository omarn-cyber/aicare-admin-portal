using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Prompts;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class PromptService : IPromptService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PromptService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PromptDto?> GetByIdAsync(Guid promptid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid, cancellationToken);
        return entity == null ? null : _mapper.Map<PromptDto>(entity);
    }

    public async Task<PaginatedResponse<PromptDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Prompts.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || (f.Description != null && f.Description.Contains(search, StringComparison.OrdinalIgnoreCase)) || f.Language.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<PromptDto>>(paginatedItems);

        return new PaginatedResponse<PromptDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PromptDto> CreateAsync(CreatePromptDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Prompt>(createDto);
        entity.PromptId = Guid.NewGuid();

        await _unitOfWork.Prompts.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PromptDto>(entity);
    }

    public async Task<PromptDto?> UpdateAsync(Guid promptid, UpdatePromptDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.Name != null)
            entity.Name = updateDto.Name;
        if (updateDto.Description != null)
            entity.Description = updateDto.Description;
        if (updateDto.PromptText != null)
            entity.Content = updateDto.PromptText;
        if (updateDto.Language != null)
            entity.Language = updateDto.Language;
        if (updateDto.Version.HasValue)
            entity.Version = updateDto.Version.Value;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.Prompts.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PromptDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid promptid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.Prompts.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
