namespace DigitalMarketing.Domain.Common.Ids;

public readonly struct LeadId : IEquatable<LeadId>
{
    public Guid Value { get; }

    public LeadId(Guid value) => Value = value;

    public static LeadId New() => new(Guid.NewGuid());

    public bool Equals(LeadId other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is LeadId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();

    public static bool operator ==(LeadId left, LeadId right) => left.Equals(right);
    public static bool operator !=(LeadId left, LeadId right) => !left.Equals(right);

    public static implicit operator Guid(LeadId id) => id.Value;
    public static implicit operator LeadId(Guid id) => new(id);
}
