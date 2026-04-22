using DigitalMarketing.Domain.Aggregates.Platform;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketing.Infrastructure.Persistence.Configurations;

public class PlatformConfiguration : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.ToTable("Platforms");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, value => new PlatformId(value));

        builder.Property(p => p.Type)
            .HasConversion(v => v.ToString(), v => Enum.Parse<PlatformType>(v));

        builder.Property(p => p.OAuthToken).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.WebhookSecret).IsRequired().HasMaxLength(500);

        builder.HasIndex(p => p.Type).IsUnique();

        builder.Ignore(p => p.DomainEvents);
    }
}
