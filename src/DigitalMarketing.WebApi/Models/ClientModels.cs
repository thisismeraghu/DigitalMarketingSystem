namespace DigitalMarketing.WebApi.Models;

public record CreateClientRequest(string Name, string Industry, string ContactEmail);

public record UpdateClientPermissionsRequest(
    bool CanViewAds,
    bool CanViewLeads,
    bool CanViewStats,
    bool CanExportLeads);
