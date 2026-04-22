using DigitalMarketing.Domain.Aggregates.Platform;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.Interfaces;

public interface IPlatformRepository
{
    Task<Platform?> GetByIdAsync(PlatformId id, CancellationToken ct = default);
    Task<Platform?> GetByTypeAsync(PlatformType type, CancellationToken ct = default);
    Task<IReadOnlyList<Platform>> GetAllActiveAsync(CancellationToken ct = default);
    void Add(Platform platform);
    void Update(Platform platform);
}
