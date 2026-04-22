using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketing.Infrastructure.Persistence.Configurations;

public class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.ToTable("Leads");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id)
            .HasConversion(id => id.Value, value => new LeadId(value));

        builder.Property(l => l.AdId)
            .HasConversion(id => id.Value, value => new AdId(value));

        builder.Property(l => l.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(l => l.Name).HasMaxLength(200);
        builder.Property(l => l.Email).HasMaxLength(200);

        builder.Property(l => l.Platform)
            .HasConversion(v => v.ToString(), v => Enum.Parse<PlatformType>(v));

        builder.Property(l => l.RawPayload).HasColumnType("jsonb");

        builder.HasIndex(l => l.AdId);
        builder.HasIndex(l => l.CapturedAt);

        builder.Ignore(l => l.DomainEvents);
    }
}
