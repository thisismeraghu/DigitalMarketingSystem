using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketing.Infrastructure.Persistence.Configurations;

public class AdConfiguration : IEntityTypeConfiguration<Ad>
{
    public void Configure(EntityTypeBuilder<Ad> builder)
    {
        builder.ToTable("Ads");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasConversion(id => id.Value, value => new AdId(value));

        builder.Property(a => a.ClientId)
            .HasConversion(id => id.Value, value => new ClientId(value));

        builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Description).IsRequired();
        builder.Property(a => a.FileUrl).IsRequired().HasMaxLength(500);

        builder.Property(a => a.CreativeType)
            .HasConversion(v => v.ToString(), v => Enum.Parse<CreativeType>(v));

        builder.Property(a => a.Status)
            .HasConversion(v => v.ToString(), v => Enum.Parse<AdStatus>(v));

        builder.Property<List<PlatformType>>("Platforms")
            .HasColumnName("TargetPlatforms")
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v.Select(p => p.ToString()).ToList(), (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions?)null)!
                    .Select(s => Enum.Parse<PlatformType>(s)).ToList());

        builder.Property<Dictionary<PlatformType, string>>("ExternalIds")
            .HasColumnName("ExternalIds")
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(
                    v.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value), (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v, (System.Text.Json.JsonSerializerOptions?)null)!
                    .ToDictionary(kv => Enum.Parse<PlatformType>(kv.Key), kv => kv.Value));

        builder.HasIndex(a => a.ClientId);
        builder.HasIndex(a => a.Status);

        builder.Ignore(a => a.TargetPlatforms);
        builder.Ignore(a => a.DomainEvents);
    }
}
