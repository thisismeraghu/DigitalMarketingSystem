using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record PermissionsChangedEvent(ClientId ClientId) : IDomainEvent;
