using FluentValidation;

namespace DigitalMarketing.Application.Ads.CreateAd;

public class CreateAdCommandValidator : AbstractValidator<CreateAdCommand>
{
    public CreateAdCommandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(120);

        RuleFor(x => x.Description).NotEmpty();

        RuleFor(x => x.CreativeType).NotEmpty();

        RuleFor(x => x.FileUrl)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("FileUrl must be a valid URL.");

        RuleFor(x => x.TargetPlatforms)
            .NotEmpty()
            .WithMessage("At least one target platform is required.");
    }
}
