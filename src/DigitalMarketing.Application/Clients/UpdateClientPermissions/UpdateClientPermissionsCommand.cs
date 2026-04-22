using MediatR;

namespace DigitalMarketing.Application.Clients.UpdateClientPermissions;

public record UpdateClientPermissionsCommand(
    Guid ClientId,
    bool CanViewAds,
    bool CanViewLeads,
    bool CanViewStats,
    bool CanExportLeads) : IRequest;
