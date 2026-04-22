using MediatR;

namespace DigitalMarketing.Application.Clients.CreateClient;

public record CreateClientCommand(string Name, string Industry, string ContactEmail) : IRequest<Guid>;
