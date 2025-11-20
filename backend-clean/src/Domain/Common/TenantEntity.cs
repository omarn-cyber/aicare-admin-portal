using AICare.Domain.Entities;

namespace AICare.Domain.Common;

public abstract class TenantEntity : BaseEntity
{
    public Guid FacilityId { get; protected set; }
    public virtual Facility? Facility { get; protected set; }

    protected TenantEntity() : base() { }

    protected TenantEntity(Guid facilityId) : base()
    {
        FacilityId = facilityId;
    }
}
