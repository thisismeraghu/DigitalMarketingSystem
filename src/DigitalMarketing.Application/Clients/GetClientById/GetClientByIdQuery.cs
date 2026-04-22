using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Clients.GetClientById;

public record GetClientByIdQuery(Guid ClientId) : IRequest<ClientDto>;
