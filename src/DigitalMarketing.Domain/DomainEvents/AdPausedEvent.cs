using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record AdPausedEvent(AdId AdId) : IDomainEvent;
