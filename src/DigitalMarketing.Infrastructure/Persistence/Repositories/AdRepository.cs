using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketing.Infrastructure.Persistence.Repositories;

public class AdRepository : IAdRepository
{
    private readonly AppDbContext _context;

    public AdRepository(AppDbContext context) => _context = context;

    public async Task<Ad?> GetByIdAsync(AdId id, CancellationToken ct = default)
        => await _context.Ads.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<Ad?> GetByExternalIdAsync(string externalId, PlatformType platform, CancellationToken ct = default)
    {
        var ads = await _context.Ads.ToListAsync(ct);
        return ads.FirstOrDefault(a => a.GetExternalId(platform) == externalId);
    }

    public async Task<IReadOnlyList<Ad>> GetByClientIdAsync(ClientId clientId, AdStatus? status = null, CancellationToken ct = default)
    {
        var query = _context.Ads.Where(a => a.ClientId == clientId);
        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);
        return await query.ToListAsync(ct);
    }

    public void Add(Ad ad) => _context.Ads.Add(ad);

    public void Update(Ad ad) => _context.Ads.Update(ad);

    public void Remove(Ad ad) => _context.Ads.Remove(ad);
}
