namespace DigitalMarketing.Application.Common.DTOs;

public record AdDto(
    Guid Id,
    Guid ClientId,
    string Title,
    string Description,
    string CreativeType,
    string FileUrl,
    List<string> TargetPlatforms,
    string Status,
    DateTime? PublishedAt,
    DateTime CreatedAt);
