using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record PlatformConnectedEvent(PlatformId PlatformId, PlatformType Type) : IDomainEvent;
