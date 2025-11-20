using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.IntegrationProfiles;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class IntegrationProfileService : IIntegrationProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public IntegrationProfileService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IntegrationProfileDto?> GetByIdAsync(Guid integrationprofileid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(integrationprofileid, cancellationToken);
        return entity == null ? null : _mapper.Map<IntegrationProfileDto>(entity);
    }

    public async Task<PaginatedResponse<IntegrationProfileDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.IntegrationProfiles.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.ActionType.Contains(search, StringComparison.OrdinalIgnoreCase) || f.DataType.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<IntegrationProfileDto>>(paginatedItems);

        return new PaginatedResponse<IntegrationProfileDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<IntegrationProfileDto> CreateAsync(CreateIntegrationProfileDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<IntegrationProfile>(createDto);
        entity.IntegrationProfileId = Guid.NewGuid();

        await _unitOfWork.IntegrationProfiles.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<IntegrationProfileDto>(entity);
    }

    public async Task<IntegrationProfileDto?> UpdateAsync(Guid integrationprofileid, UpdateIntegrationProfileDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(integrationprofileid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.ProfileId.HasValue)
            entity.ProfileId = updateDto.ProfileId.Value;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.ActionType != null)
            entity.ActionType = updateDto.ActionType;
        if (updateDto.DataType != null)
            entity.DataType = updateDto.DataType;
        if (updateDto.ApiDefinitionId != null)
            entity.ApiDefinitionId = updateDto.ApiDefinitionId;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.IntegrationProfiles.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<IntegrationProfileDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid integrationprofileid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(integrationprofileid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.IntegrationProfiles.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
