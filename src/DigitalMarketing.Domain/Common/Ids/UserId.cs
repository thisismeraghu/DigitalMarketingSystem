namespace DigitalMarketing.Domain.Common.Ids;

public readonly struct UserId : IEquatable<UserId>
{
    public Guid Value { get; }

    public UserId(Guid value) => Value = value;

    public static UserId New() => new(Guid.NewGuid());

    public bool Equals(UserId other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is UserId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();

    public static bool operator ==(UserId left, UserId right) => left.Equals(right);
    public static bool operator !=(UserId left, UserId right) => !left.Equals(right);

    public static implicit operator Guid(UserId id) => id.Value;
    public static implicit operator UserId(Guid id) => new(id);
}
