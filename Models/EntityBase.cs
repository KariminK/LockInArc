public abstract class EntityBase
{
    public Guid Id { get; private init; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; private set; } = DateTimeOffset.UtcNow;

    public void UpdateLastModified()
    {
        ModifiedAt = DateTimeOffset.UtcNow;
    }
}