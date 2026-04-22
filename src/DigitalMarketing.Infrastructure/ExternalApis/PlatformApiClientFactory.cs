using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace DigitalMarketing.Infrastructure.ExternalApis;

public class PlatformApiClientFactory : IPlatformApiClientFactory
{
    private readonly IServiceProvider _serviceProvider;

    public PlatformApiClientFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IPlatformApiClient Create(PlatformType platform)
    {
        return platform switch
        {
            PlatformType.LinkedIn => _serviceProvider.GetRequiredService<LinkedInApiClient>(),
            PlatformType.WhatsApp => _serviceProvider.GetRequiredService<WhatsAppApiClient>(),
            PlatformType.Instagram => _serviceProvider.GetRequiredService<InstagramApiClient>(),
            _ => throw new ArgumentOutOfRangeException(nameof(platform), $"No API client registered for {platform}")
        };
    }
}
