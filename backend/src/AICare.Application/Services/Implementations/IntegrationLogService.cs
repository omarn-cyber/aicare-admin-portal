using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.IntegrationLogs;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class IntegrationLogService : IIntegrationLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public IntegrationLogService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IntegrationLogDto?> GetByIdAsync(Guid integrationlogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(integrationlogid, cancellationToken);
        return entity == null ? null : _mapper.Map<IntegrationLogDto>(entity);
    }

    public async Task<PaginatedResponse<IntegrationLogDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.IntegrationLogs.GetAllAsync(cancellationToken);


        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<IntegrationLogDto>>(paginatedItems);

        return new PaginatedResponse<IntegrationLogDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<IntegrationLogDto> CreateAsync(CreateIntegrationLogDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<IntegrationLog>(createDto);
        entity.IntegrationLogId = Guid.NewGuid();

        await _unitOfWork.IntegrationLogs.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<IntegrationLogDto>(entity);
    }

    public async Task<IntegrationLogDto?> UpdateAsync(Guid integrationlogid, UpdateIntegrationLogDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(integrationlogid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.LogId.HasValue)
            entity.LogId = updateDto.LogId.Value;
        if (updateDto.ProfileId != null)
            entity.ProfileId = updateDto.ProfileId;
        if (updateDto.ApiDefinitionId != null)
            entity.ApiDefinitionId = updateDto.ApiDefinitionId;
        if (updateDto.RequestPayload != null)
            entity.RequestPayload = updateDto.RequestPayload;
        if (updateDto.ResponsePayload != null)
            entity.ResponsePayload = updateDto.ResponsePayload;
        if (updateDto.StatusCode != null)
            entity.StatusCode = updateDto.StatusCode;
        if (updateDto.IsSuccess.HasValue)
            entity.IsSuccess = updateDto.IsSuccess.Value;
        if (updateDto.ErrorMessage != null)
            entity.ErrorMessage = updateDto.ErrorMessage;
        if (updateDto.ExecutionTime.HasValue)
            entity.ExecutionTime = updateDto.ExecutionTime.Value;
        if (updateDto.Timestamp.HasValue)
            entity.Timestamp = updateDto.Timestamp.Value;

        _unitOfWork.IntegrationLogs.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<IntegrationLogDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid integrationlogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(integrationlogid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.IntegrationLogs.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
