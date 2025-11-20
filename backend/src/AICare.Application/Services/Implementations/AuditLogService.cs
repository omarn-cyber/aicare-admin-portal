using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AuditLogs;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class AuditLogService : IAuditLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AuditLogService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AuditLogDto?> GetByIdAsync(Guid auditlogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(auditlogid, cancellationToken);
        return entity == null ? null : _mapper.Map<AuditLogDto>(entity);
    }

    public async Task<PaginatedResponse<AuditLogDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.AuditLogs.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.EntityType.Contains(search, StringComparison.OrdinalIgnoreCase) || f.ActionType.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<AuditLogDto>>(paginatedItems);

        return new PaginatedResponse<AuditLogDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AuditLogDto> CreateAsync(CreateAuditLogDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<AuditLog>(createDto);
        entity.AuditLogId = Guid.NewGuid();

        await _unitOfWork.AuditLogs.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AuditLogDto>(entity);
    }

    public async Task<AuditLogDto?> UpdateAsync(Guid auditlogid, UpdateAuditLogDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(auditlogid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.LogId.HasValue)
            entity.LogId = updateDto.LogId.Value;
        if (updateDto.ActionType != null)
            entity.ActionType = updateDto.ActionType;
        if (updateDto.EntityType != null)
            entity.EntityType = updateDto.EntityType;
        if (updateDto.EntityId != null)
            entity.EntityId = updateDto.EntityId;
        if (updateDto.UserId != null)
            entity.UserId = updateDto.UserId;
        if (updateDto.FacilityId != null)
            entity.FacilityId = updateDto.FacilityId;
        if (updateDto.Changes != null)
            entity.Changes = updateDto.Changes;
        if (updateDto.Timestamp.HasValue)
            entity.Timestamp = updateDto.Timestamp.Value;

        _unitOfWork.AuditLogs.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AuditLogDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid auditlogid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(auditlogid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.AuditLogs.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
