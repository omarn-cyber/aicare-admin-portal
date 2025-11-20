using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AIProviders;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class AIProviderService : IAIProviderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AIProviderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AIProviderDto?> GetByIdAsync(Guid aiproviderid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(aiproviderid, cancellationToken);
        return entity == null ? null : _mapper.Map<AIProviderDto>(entity);
    }

    public async Task<PaginatedResponse<AIProviderDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.AIProviders.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.ProviderName.Contains(search, StringComparison.OrdinalIgnoreCase) || f.Model.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<AIProviderDto>>(paginatedItems);

        return new PaginatedResponse<AIProviderDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AIProviderDto> CreateAsync(CreateAIProviderDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<AIProvider>(createDto);
        entity.AIProviderId = Guid.NewGuid();

        await _unitOfWork.AIProviders.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AIProviderDto>(entity);
    }

    public async Task<AIProviderDto?> UpdateAsync(Guid aiproviderid, UpdateAIProviderDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(aiproviderid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.ProviderId.HasValue)
            entity.ProviderId = updateDto.ProviderId.Value;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.ProviderName != null)
            entity.ProviderName = updateDto.ProviderName;
        if (updateDto.ApiKey != null)
            entity.ApiKey = updateDto.ApiKey;
        if (updateDto.Model != null)
            entity.Model = updateDto.Model;
        if (updateDto.Temperature != null)
            entity.Temperature = updateDto.Temperature;
        if (updateDto.MaxTokens != null)
            entity.MaxTokens = updateDto.MaxTokens;
        if (updateDto.IsActive.HasValue)
            entity.IsActive = updateDto.IsActive.Value;

        _unitOfWork.AIProviders.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AIProviderDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid aiproviderid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(aiproviderid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.AIProviders.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
