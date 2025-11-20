using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.TokenUsageLogs;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class TokenUsageLogService : ITokenUsageLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TokenUsageLogService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TokenUsageLogDto?> GetByIdAsync(Guid tokenusagelogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(tokenusagelogid, cancellationToken);
        return entity == null ? null : _mapper.Map<TokenUsageLogDto>(entity);
    }

    public async Task<PaginatedResponse<TokenUsageLogDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.TokenUsageLogs.GetAllAsync(cancellationToken);


        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<TokenUsageLogDto>>(paginatedItems);

        return new PaginatedResponse<TokenUsageLogDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<TokenUsageLogDto> CreateAsync(CreateTokenUsageLogDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<TokenUsageLog>(createDto);
        entity.TokenUsageLogId = Guid.NewGuid();

        await _unitOfWork.TokenUsageLogs.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TokenUsageLogDto>(entity);
    }

    public async Task<TokenUsageLogDto?> UpdateAsync(Guid tokenusagelogid, UpdateTokenUsageLogDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(tokenusagelogid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.LogId.HasValue)
            entity.LogId = updateDto.LogId.Value;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.ProviderId != null)
            entity.ProviderId = updateDto.ProviderId;
        if (updateDto.PromptTokens != null)
            entity.PromptTokens = updateDto.PromptTokens;
        if (updateDto.CompletionTokens != null)
            entity.CompletionTokens = updateDto.CompletionTokens;
        if (updateDto.TotalTokens != null)
            entity.TotalTokens = updateDto.TotalTokens;
        if (updateDto.Cost != null)
            entity.Cost = updateDto.Cost;
        if (updateDto.Timestamp.HasValue)
            entity.Timestamp = updateDto.Timestamp.Value;

        _unitOfWork.TokenUsageLogs.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TokenUsageLogDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid tokenusagelogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(tokenusagelogid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.TokenUsageLogs.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
