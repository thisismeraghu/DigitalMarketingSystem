namespace DigitalMarketing.Domain.Common.Ids;

public readonly struct AdId : IEquatable<AdId>
{
    public Guid Value { get; }

    public AdId(Guid value) => Value = value;

    public static AdId New() => new(Guid.NewGuid());

    public bool Equals(AdId other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is AdId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();

    public static bool operator ==(AdId left, AdId right) => left.Equals(right);
    public static bool operator !=(AdId left, AdId right) => !left.Equals(right);

    public static implicit operator Guid(AdId id) => id.Value;
    public static implicit operator AdId(Guid id) => new(id);
}
