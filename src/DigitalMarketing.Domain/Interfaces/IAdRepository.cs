using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.Interfaces;

public interface IAdRepository
{
    Task<Ad?> GetByIdAsync(AdId id, CancellationToken ct = default);
    Task<Ad?> GetByExternalIdAsync(string externalId, PlatformType platform, CancellationToken ct = default);
    Task<IReadOnlyList<Ad>> GetByClientIdAsync(ClientId clientId, AdStatus? status = null, CancellationToken ct = default);
    void Add(Ad ad);
    void Update(Ad ad);
    void Remove(Ad ad);
}
