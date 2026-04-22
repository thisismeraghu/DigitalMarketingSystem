using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Common.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketing.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(id => id.Value, value => new ClientId(value));

        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Industry).IsRequired().HasMaxLength(100);
        builder.Property(c => c.ContactEmail).IsRequired().HasMaxLength(200);
        builder.Property(c => c.ContactPhone).HasMaxLength(20);
        builder.Property(c => c.LogoUrl).HasMaxLength(500);

        builder.OwnsOne(c => c.Permissions, permissions =>
        {
            permissions.Property(p => p.CanViewAds).HasColumnName("CanViewAds");
            permissions.Property(p => p.CanViewLeads).HasColumnName("CanViewLeads");
            permissions.Property(p => p.CanViewStats).HasColumnName("CanViewStats");
            permissions.Property(p => p.CanExportLeads).HasColumnName("CanExportLeads");
        });

        builder.HasIndex(c => c.ContactEmail);

        builder.Ignore(c => c.DomainEvents);
    }
}
