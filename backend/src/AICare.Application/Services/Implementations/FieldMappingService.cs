using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.FieldMappings;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class FieldMappingService : IFieldMappingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FieldMappingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FieldMappingDto?> GetByIdAsync(Guid fieldmappingid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(fieldmappingid, cancellationToken);
        return entity == null ? null : _mapper.Map<FieldMappingDto>(entity);
    }

    public async Task<PaginatedResponse<FieldMappingDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.FieldMappings.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(f => f.SourceField.Contains(search, StringComparison.OrdinalIgnoreCase) || f.TargetField.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<FieldMappingDto>>(paginatedItems);

        return new PaginatedResponse<FieldMappingDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<FieldMappingDto> CreateAsync(CreateFieldMappingDto createDto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<FieldMapping>(createDto);
        entity.FieldMappingId = Guid.NewGuid();

        await _unitOfWork.FieldMappings.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FieldMappingDto>(entity);
    }

    public async Task<FieldMappingDto?> UpdateAsync(Guid fieldmappingid, UpdateFieldMappingDto updateDto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(fieldmappingid, cancellationToken);
        if (entity == null)
            return null;

        if (updateDto.MappingId.HasValue)
            entity.MappingId = updateDto.MappingId.Value;
        if (updateDto.ProfileId != null)
            entity.ProfileId = updateDto.ProfileId;
        if (updateDto.SourceField != null)
            entity.SourceField = updateDto.SourceField;
        if (updateDto.TargetField != null)
            entity.TargetField = updateDto.TargetField;
        if (updateDto.TransformationRule != null)
            entity.TransformationRule = updateDto.TransformationRule;
        if (updateDto.IsRequired.HasValue)
            entity.IsRequired = updateDto.IsRequired.Value;

        _unitOfWork.FieldMappings.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FieldMappingDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid fieldmappingid, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(fieldmappingid, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.FieldMappings.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
