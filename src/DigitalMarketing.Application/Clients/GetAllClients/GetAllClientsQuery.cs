using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Clients.GetAllClients;

public record GetAllClientsQuery() : IRequest<IReadOnlyList<ClientDto>>;
