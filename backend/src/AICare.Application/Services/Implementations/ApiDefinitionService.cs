using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.ApiDefinitions;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class ApiDefinitionService : IApiDefinitionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ApiDefinitionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiDefinitionDto?> GetByIdAsync(Guid apidefinitionid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid, cancellationToken);
        return entity == null ? null : _mapper.Map<ApiDefinitionDto>(entity);
    }

    public async Task<PaginatedResponse<ApiDefinitionDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.ApiDefinitions.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || f.BaseUrl.Contains(search, StringComparison.OrdinalIgnoreCase) || f.PathTemplate.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<ApiDefinitionDto>>(paginatedItems);

        return new PaginatedResponse<ApiDefinitionDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ApiDefinitionDto> CreateAsync(CreateApiDefinitionDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<ApiDefinition>(createDto);
        entity.ApiDefinitionId = Guid.NewGuid();

        await _unitOfWork.ApiDefinitions.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ApiDefinitionDto>(entity);
    }

    public async Task<ApiDefinitionDto?> UpdateAsync(Guid apidefinitionid, UpdateApiDefinitionDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.Name != null)
            entity.Name = updateDto.Name;
        if (updateDto.BaseUrl != null)
            entity.BaseUrl = updateDto.BaseUrl;
        if (updateDto.PathTemplate != null)
            entity.PathTemplate = updateDto.PathTemplate;
        if (updateDto.Method != null)
            entity.Method = updateDto.Method;
        if (updateDto.AuthType != null)
            entity.AuthType = updateDto.AuthType;
        if (updateDto.AuthConfig != null)
            entity.AuthConfig = updateDto.AuthConfig;
        if (updateDto.Headers != null)
            entity.Headers = updateDto.Headers;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.ApiDefinitions.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ApiDefinitionDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid apidefinitionid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.ApiDefinitions.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
