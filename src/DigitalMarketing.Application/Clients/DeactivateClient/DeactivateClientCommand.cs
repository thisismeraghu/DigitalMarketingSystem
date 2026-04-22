using MediatR;

namespace DigitalMarketing.Application.Clients.DeactivateClient;

public record DeactivateClientCommand(Guid ClientId) : IRequest;
