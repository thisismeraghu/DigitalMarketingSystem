namespace DigitalMarketing.WebApi.Models;

public record CreateAdRequest(
    Guid ClientId,
    string Title,
    string Description,
    string CreativeType,
    string FileUrl,
    List<string> TargetPlatforms);
