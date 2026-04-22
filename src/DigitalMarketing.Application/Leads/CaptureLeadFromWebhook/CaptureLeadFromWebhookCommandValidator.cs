using FluentValidation;

namespace DigitalMarketing.Application.Leads.CaptureLeadFromWebhook;

public class CaptureLeadFromWebhookCommandValidator : AbstractValidator<CaptureLeadFromWebhookCommand>
{
    public CaptureLeadFromWebhookCommandValidator()
    {
        RuleFor(x => x.AdExternalId).NotEmpty();

        RuleFor(x => x.Platform)
            .NotEmpty()
            .Must(p => Enum.TryParse<Domain.Common.Enums.PlatformType>(p, true, out _))
            .WithMessage("Platform must be a valid platform type (LinkedIn, WhatsApp, Instagram).");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .WithMessage("Phone number must be in E.164 format.");

        RuleFor(x => x.RawPayload).NotEmpty();
    }
}
