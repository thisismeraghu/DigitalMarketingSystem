using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record AdPublishedEvent(AdId AdId, ClientId ClientId, IReadOnlyList<PlatformType> Platforms) : IDomainEvent;
