
//ensures entity has an identity
namespace Attendance.Domain.Entities.Common;

public abstract class Entity<TId> : IEntity<TId>
{
    public TId Id { get; protected set; }

    protected Entity(TId id)
    {
        Id = id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Entity<TId> other) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id!.Equals(other.Id);
    }

    public override int GetHashCode() { return Id!.GetHashCode(); }
}
