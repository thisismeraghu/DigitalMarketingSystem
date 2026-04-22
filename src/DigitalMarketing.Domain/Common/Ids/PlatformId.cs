namespace DigitalMarketing.Domain.Common.Ids;

public readonly struct PlatformId : IEquatable<PlatformId>
{
    public Guid Value { get; }

    public PlatformId(Guid value) => Value = value;

    public static PlatformId New() => new(Guid.NewGuid());

    public bool Equals(PlatformId other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is PlatformId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();

    public static bool operator ==(PlatformId left, PlatformId right) => left.Equals(right);
    public static bool operator !=(PlatformId left, PlatformId right) => !left.Equals(right);

    public static implicit operator Guid(PlatformId id) => id.Value;
    public static implicit operator PlatformId(Guid id) => new(id);
}
