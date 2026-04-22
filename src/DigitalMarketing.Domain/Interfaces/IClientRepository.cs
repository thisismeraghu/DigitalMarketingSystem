using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.Interfaces;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(ClientId id, CancellationToken ct = default);
    Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default);
    void Add(Client client);
    void Update(Client client);
}
