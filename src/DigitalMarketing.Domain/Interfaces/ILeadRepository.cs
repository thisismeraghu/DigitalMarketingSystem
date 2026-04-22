using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.Interfaces;

public interface ILeadRepository
{
    Task<Lead?> GetByIdAsync(LeadId id, CancellationToken ct = default);
    Task<(IReadOnlyList<Lead> Items, int Total)> GetByAdIdAsync(AdId adId, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<Lead>> GetByClientIdAsync(ClientId clientId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    void Add(Lead lead);
    void Remove(Lead lead);
}
