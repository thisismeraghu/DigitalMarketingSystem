using FluentValidation;

namespace DigitalMarketing.Application.Clients.UpdateClientPermissions;

public class UpdateClientPermissionsCommandValidator : AbstractValidator<UpdateClientPermissionsCommand>
{
    public UpdateClientPermissionsCommandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
    }
}
