using FluentValidation;

namespace DigitalMarketing.Application.Clients.DeactivateClient;

public class DeactivateClientCommandValidator : AbstractValidator<DeactivateClientCommand>
{
    public DeactivateClientCommandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
    }
}
