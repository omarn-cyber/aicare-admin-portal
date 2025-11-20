using AutoMapper;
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

    public async Task<IEnumerable<FacilityDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var facilities = await _unitOfWork.Facilities.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<FacilityDto>>(facilities);
    }

    public async Task<FacilityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(id, cancellationToken);
        return facility == null ? null : _mapper.Map<FacilityDto>(facility);
    }

    public async Task<FacilityDto> CreateAsync(CreateFacilityDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var facility = Facility.Create(
            dto.Name,
            dto.Type,
            createdBy,
            dto.Description,
            dto.Address,
            dto.ContactEmail,
            dto.ContactPhone);

        await _unitOfWork.Facilities.AddAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FacilityDto>(facility);
    }

    public async Task<FacilityDto?> UpdateAsync(Guid id, UpdateFacilityDto dto, string updatedBy, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(id, cancellationToken);
        if (facility == null) return null;

        facility.Update(
            dto.Name,
            dto.Description,
            dto.Address,
            dto.ContactEmail,
            dto.ContactPhone,
            updatedBy);

        await _unitOfWork.Facilities.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FacilityDto>(facility);
    }

    public async Task<bool> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(id, cancellationToken);
        if (facility == null) return false;

        facility.MarkAsDeleted(deletedBy);
        await _unitOfWork.Facilities.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(id, cancellationToken);
        if (facility == null) return false;

        facility.Activate();
        await _unitOfWork.Facilities.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var facility = await _unitOfWork.Facilities.GetByExternalIdAsync(id, cancellationToken);
        if (facility == null) return false;

        facility.Deactivate();
        await _unitOfWork.Facilities.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
