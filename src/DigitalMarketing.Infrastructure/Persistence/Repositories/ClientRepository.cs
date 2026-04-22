using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketing.Infrastructure.Persistence.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context) => _context = context;

    public async Task<Client?> GetByIdAsync(ClientId id, CancellationToken ct = default)
        => await _context.Clients.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default)
        => await _context.Clients.ToListAsync(ct);

    public void Add(Client client) => _context.Clients.Add(client);

    public void Update(Client client) => _context.Clients.Update(client);
}
