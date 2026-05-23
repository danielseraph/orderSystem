// OrderSystem.Infrastructure/Persistence/Configurations/WebhookOutboxConfiguration.cs
namespace OrderSystem.Infrastructure.Persistence.Configurations;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WebhookOutboxConfiguration : IEntityTypeConfiguration<WebhookOutboxEntry>
{
    public void Configure(EntityTypeBuilder<WebhookOutboxEntry> builder)
    {
        builder.ToTable("webhook_outbox");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id).ValueGeneratedNever();
        builder.Property(w => w.MerchantId).IsRequired();

        builder.Property(w => w.EventType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.Payload)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(w => w.TargetUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(w => w.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(w => w.AttemptCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(w => w.NextRetryAt);
        builder.Property(w => w.LastError).HasMaxLength(1000);

        builder.HasIndex(w => w.Status);
        builder.HasIndex(w => w.MerchantId);
        builder.HasIndex(w => w.NextRetryAt);

        builder.Property(w => w.CreatedAt).IsRequired();
        builder.Property(w => w.UpdatedAt).IsRequired();
    }
}