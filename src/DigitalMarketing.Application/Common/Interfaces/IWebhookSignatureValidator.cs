using DigitalMarketing.Domain.Common.Enums;

namespace DigitalMarketing.Application.Common.Interfaces;

public interface IWebhookSignatureValidator
{
    bool Validate(string rawBody, string signature, PlatformType platform);
}
