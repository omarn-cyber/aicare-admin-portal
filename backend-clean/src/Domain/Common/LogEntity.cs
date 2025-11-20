namespace AICare.Domain.Common;

public abstract class LogEntity
{
    public long Id { get; protected set; }
    public Guid ExternalId { get; protected set; }
    public DateTime CreatedAt { get; protected set; }

    protected LogEntity()
    {
        ExternalId = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }
}
