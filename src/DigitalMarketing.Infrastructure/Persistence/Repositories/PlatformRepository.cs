using DigitalMarketing.Domain.Aggregates.Platform;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketing.Infrastructure.Persistence.Repositories;

public class PlatformRepository : IPlatformRepository
{
    private readonly AppDbContext _context;

    public PlatformRepository(AppDbContext context) => _context = context;

    public async Task<Platform?> GetByIdAsync(PlatformId id, CancellationToken ct = default)
        => await _context.Platforms.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Platform?> GetByTypeAsync(PlatformType type, CancellationToken ct = default)
        => await _context.Platforms.FirstOrDefaultAsync(p => p.Type == type, ct);

    public async Task<IReadOnlyList<Platform>> GetAllActiveAsync(CancellationToken ct = default)
        => await _context.Platforms.Where(p => p.IsActive).ToListAsync(ct);

    public void Add(Platform platform) => _context.Platforms.Add(platform);

    public void Update(Platform platform) => _context.Platforms.Update(platform);
}
