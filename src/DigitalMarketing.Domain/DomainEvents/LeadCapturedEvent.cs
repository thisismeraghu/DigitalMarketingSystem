using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;

namespace DigitalMarketing.Domain.DomainEvents;

public record LeadCapturedEvent(LeadId LeadId, AdId AdId, PlatformType Platform) : IDomainEvent;
