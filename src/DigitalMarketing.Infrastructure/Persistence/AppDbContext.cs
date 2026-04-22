using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Aggregates.Platform;
using DigitalMarketing.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketing.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    private readonly IMediator _mediator;

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Ad> Ads => Set<Ad>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Platform> Platforms => Set<Platform>();

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEntities = ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        domainEntities.ForEach(e => e.ClearDomainEvents());

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in domainEvents)
        {
            await _mediator.Publish(domainEvent, cancellationToken);
        }

        return result;
    }
}
