// OrderSystem.Infrastructure/Persistence/Configurations/OrderConfiguration.cs
namespace OrderSystem.Infrastructure.Persistence.Configurations;

using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId).IsRequired();
        builder.Property(o => o.MerchantId).IsRequired();

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()  // store as string — readable in DB
            .HasMaxLength(50);

        // Map Money value object to two columns
        builder.OwnsOne(o => o.TotalAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("total_amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(o => o.IdempotencyKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.CancellationReason)
            .HasMaxLength(500);

        // One order has many items
        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(o => o.IdempotencyKey).IsUnique();
        builder.HasIndex(o => o.CustomerId);
        builder.HasIndex(o => o.MerchantId);
        builder.HasIndex(o => o.Status);

        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.UpdatedAt).IsRequired();

        // Tell EF how to access the private _items collection
        builder.Metadata
            .FindNavigation(nameof(Order.Items))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}