using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AIQuotas;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class AIQuotaService : IAIQuotaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AIQuotaService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AIQuotaDto?> GetByIdAsync(Guid aiquotaid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(aiquotaid, cancellationToken);
        return entity == null ? null : _mapper.Map<AIQuotaDto>(entity);
    }

    public async Task<PaginatedResponse<AIQuotaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.AIQuotas.GetAllAsync(cancellationToken);


        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<AIQuotaDto>>(paginatedItems);

        return new PaginatedResponse<AIQuotaDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AIQuotaDto> CreateAsync(CreateAIQuotaDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<AIQuota>(createDto);
        entity.QuotaId = Guid.NewGuid();

        await _unitOfWork.AIQuotas.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AIQuotaDto>(entity);
    }

    public async Task<AIQuotaDto?> UpdateAsync(Guid aiquotaid, UpdateAIQuotaDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(aiquotaid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.QuotaId.HasValue)
            entity.QuotaId = updateDto.QuotaId.Value;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.TokenLimit != null)
            entity.TokenLimit = updateDto.TokenLimit;
        if (updateDto.TokensUsed.HasValue)
            entity.TokensUsed = updateDto.TokensUsed.Value;
        if (updateDto.ResetPeriod != null)
            entity.ResetPeriod = updateDto.ResetPeriod;
        if (updateDto.LastReset.HasValue)
            entity.LastReset = updateDto.LastReset.Value;

        _unitOfWork.AIQuotas.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AIQuotaDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid aiquotaid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(aiquotaid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.AIQuotas.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
