namespace DigitalMarketing.Application.Common.DTOs;

public record PlatformDto(Guid Id, string Type, bool IsActive, DateTime? LastSyncAt);
