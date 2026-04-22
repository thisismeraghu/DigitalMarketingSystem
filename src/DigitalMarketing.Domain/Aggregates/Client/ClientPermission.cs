namespace DigitalMarketing.Domain.Aggregates.Client;

public class ClientPermission : IEquatable<ClientPermission>
{
    public bool CanViewAds { get; private set; }
    public bool CanViewLeads { get; private set; }
    public bool CanViewStats { get; private set; }
    public bool CanExportLeads { get; private set; }

    private ClientPermission() { }

    public ClientPermission(bool canViewAds, bool canViewLeads, bool canViewStats, bool canExportLeads)
    {
        CanViewAds = canViewAds;
        CanViewLeads = canViewLeads;
        CanViewStats = canViewStats;
        CanExportLeads = canExportLeads;
    }

    public static ClientPermission Default() => new(false, false, false, false);

    public bool Equals(ClientPermission? other)
    {
        if (other is null) return false;
        return CanViewAds == other.CanViewAds
            && CanViewLeads == other.CanViewLeads
            && CanViewStats == other.CanViewStats
            && CanExportLeads == other.CanExportLeads;
    }

    public override bool Equals(object? obj) => Equals(obj as ClientPermission);

    public override int GetHashCode() => HashCode.Combine(CanViewAds, CanViewLeads, CanViewStats, CanExportLeads);
}
