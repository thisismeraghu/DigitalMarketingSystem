namespace DigitalMarketing.Application.Common.DTOs;

public record LeadDto(Guid Id, Guid AdId, string Platform, string PhoneNumber, string? Name, string? Email, DateTime CapturedAt);
