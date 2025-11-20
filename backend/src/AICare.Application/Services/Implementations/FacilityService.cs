using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.Facilities;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class FacilityService : IFacilityService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FacilityService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FacilityDto?> GetByIdAsync(Guid facilityId, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityId, cancellationToken);
        return facility == null ? null : _mapper.Map<FacilityDto>(facility);
    }

    public async Task<PaginatedResponse<FacilityDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var facilities = await _unitOfWork.Facilities.GetAllAsync(cancellationToken);

        // Apply filters
        if (!string.IsNullOrWhiteSpace(search))
        {
            facilities = facilities.Where(f =>
                f.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (f.Location != null && f.Location.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                (f.ContactEmail != null && f.ContactEmail.Contains(search, StringComparison.OrdinalIgnoreCase))
            );
        }

        if (isActive.HasValue)
        {
            facilities = facilities.Where(f => f.IsActive == isActive.Value);
        }

        var totalCount = facilities.Count();
        var items = facilities
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var facilitiesDto = _mapper.Map<List<FacilityDto>>(items);

        return new PaginatedResponse<FacilityDto>
        {
            Data = facilitiesDto,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<FacilityDto> CreateAsync(CreateFacilityDto createDto, CancellationToken cancellationToken = default)
    {
        var facility = _mapper.Map<Facility>(createDto);
        facility.FacilityId = Guid.NewGuid();
        facility.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Facilities.AddAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FacilityDto>(facility);
    }

    public async Task<FacilityDto?> UpdateAsync(Guid facilityId, UpdateFacilityDto updateDto, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityId, cancellationToken);
        if (facility == null)
            return null;

        // Update only provided fields
        if (updateDto.Name != null)
            facility.Name = updateDto.Name;
        if (updateDto.Location != null)
            facility.Location = updateDto.Location;
        if (updateDto.ContactEmail != null)
            facility.ContactEmail = updateDto.ContactEmail;
        if (updateDto.ContactPhone != null)
            facility.ContactPhone = updateDto.ContactPhone;
        if (updateDto.IsActive.HasValue)
            facility.IsActive = updateDto.IsActive.Value;

        facility.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Facilities.UpdateAsync(facility);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FacilityDto>(facility);
    }

    public async Task<bool> DeleteAsync(Guid facilityId, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityId, cancellationToken);
        if (facility == null)
            return false;

        _unitOfWork.Facilities.DeleteAsync(facility);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ExistsAsync(Guid facilityId, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityId, cancellationToken);
        return facility != null;
    }
}
