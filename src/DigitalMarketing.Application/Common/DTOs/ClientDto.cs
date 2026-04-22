namespace DigitalMarketing.Application.Common.DTOs;

public record ClientDto(Guid Id, string Name, string Industry, string ContactEmail, bool IsActive, ClientPermissionDto Permissions);

public record ClientPermissionDto(bool CanViewAds, bool CanViewLeads, bool CanViewStats, bool CanExportLeads);
