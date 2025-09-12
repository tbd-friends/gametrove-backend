using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pricecharting.domain;
using pricecharting.domain.Entities;

namespace pricecharting.infrastructure.Configurations;

public class PriceChartingSnapshotConfiguration : IEntityTypeConfiguration<PriceChartingSnapshot>
{
    public void Configure(EntityTypeBuilder<PriceChartingSnapshot> builder)
    {
        builder.ToTable("PriceChartingSnapshot");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CompleteInBoxPrice)
            .HasColumnType("decimal(7,2)");
        builder.Property(p => p.LoosePrice)
            .HasColumnType("decimal(7,2)");
        builder.Property(p => p.NewPrice)
            .HasColumnType("decimal(7,2)");

        builder.HasMany(p => p.History)
            .WithOne()
            .HasForeignKey(k => k.PriceChartingId)
            .HasPrincipalKey(k => k.PriceChartingId);
    }
}