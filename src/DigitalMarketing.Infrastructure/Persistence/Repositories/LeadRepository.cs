using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketing.Infrastructure.Persistence.Repositories;

public class LeadRepository : ILeadRepository
{
    private readonly AppDbContext _context;

    public LeadRepository(AppDbContext context) => _context = context;

    public async Task<Lead?> GetByIdAsync(LeadId id, CancellationToken ct = default)
        => await _context.Leads.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<(IReadOnlyList<Lead> Items, int Total)> GetByAdIdAsync(AdId adId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Leads.Where(l => l.AdId == adId);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(l => l.CapturedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<IReadOnlyList<Lead>> GetByClientIdAsync(ClientId clientId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var adIds = await _context.Ads
            .Where(a => a.ClientId == clientId)
            .Select(a => a.Id)
            .ToListAsync(ct);

        var query = _context.Leads.Where(l => adIds.Contains(l.AdId));

        if (from.HasValue)
            query = query.Where(l => l.CapturedAt >= from.Value);
        if (to.HasValue)
            query = query.Where(l => l.CapturedAt <= to.Value);

        return await query.OrderByDescending(l => l.CapturedAt).ToListAsync(ct);
    }

    public void Add(Lead lead) => _context.Leads.Add(lead);

    public void Remove(Lead lead) => _context.Leads.Remove(lead);
}
