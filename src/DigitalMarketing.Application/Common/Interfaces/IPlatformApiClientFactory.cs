using DigitalMarketing.Domain.Common.Enums;

namespace DigitalMarketing.Application.Common.Interfaces;

public interface IPlatformApiClientFactory
{
    IPlatformApiClient Create(PlatformType platform);
}
