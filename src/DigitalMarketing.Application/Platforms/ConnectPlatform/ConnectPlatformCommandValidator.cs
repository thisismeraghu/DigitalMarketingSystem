using FluentValidation;

namespace DigitalMarketing.Application.Platforms.ConnectPlatform;

public class ConnectPlatformCommandValidator : AbstractValidator<ConnectPlatformCommand>
{
    public ConnectPlatformCommandValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => Enum.TryParse<Domain.Common.Enums.PlatformType>(t, true, out _))
            .WithMessage("Type must be a valid platform type.");

        RuleFor(x => x.OAuthToken).NotEmpty();
        RuleFor(x => x.WebhookSecret).NotEmpty();
    }
}
