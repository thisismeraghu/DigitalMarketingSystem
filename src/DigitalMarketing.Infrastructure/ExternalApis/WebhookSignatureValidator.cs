using System.Security.Cryptography;
using System.Text;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common.Enums;
using Microsoft.Extensions.Configuration;

namespace DigitalMarketing.Infrastructure.ExternalApis;

public class WebhookSignatureValidator : IWebhookSignatureValidator
{
    private readonly IConfiguration _configuration;

    public WebhookSignatureValidator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool Validate(string rawBody, string signature, PlatformType platform)
    {
        var secret = GetSecret(platform);
        if (string.IsNullOrEmpty(secret)) return false;

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var bodyBytes = Encoding.UTF8.GetBytes(rawBody);

        using var hmac = new HMACSHA256(keyBytes);
        var computedHash = hmac.ComputeHash(bodyBytes);
        var computedSignature = Convert.ToHexStringLower(computedHash);

        var signatureToCompare = signature.StartsWith("sha256=")
            ? signature["sha256=".Length..]
            : signature;

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedSignature),
            Encoding.UTF8.GetBytes(signatureToCompare.ToLowerInvariant()));
    }

    private string? GetSecret(PlatformType platform)
    {
        return platform switch
        {
            PlatformType.LinkedIn => _configuration["LinkedIn:WebhookSecret"],
            PlatformType.WhatsApp => _configuration["WhatsApp:AppSecret"],
            PlatformType.Instagram => _configuration["Instagram:AppSecret"],
            _ => null
        };
    }
}
