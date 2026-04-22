using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record AdCreatedEvent(AdId AdId, ClientId ClientId) : IDomainEvent;
