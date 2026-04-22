namespace DigitalMarketing.Domain.Common.Ids;

public readonly struct ClientId : IEquatable<ClientId>
{
    public Guid Value { get; }

    public ClientId(Guid value) => Value = value;

    public static ClientId New() => new(Guid.NewGuid());

    public bool Equals(ClientId other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is ClientId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();

    public static bool operator ==(ClientId left, ClientId right) => left.Equals(right);
    public static bool operator !=(ClientId left, ClientId right) => !left.Equals(right);

    public static implicit operator Guid(ClientId id) => id.Value;
    public static implicit operator ClientId(Guid id) => new(id);
}
