using JoiaRara.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JoiaRara.Infrastructure.Configuration;

public class ItemBatchConfiguration : IEntityTypeConfiguration<ItemBatch>
{
    public void Configure(EntityTypeBuilder<ItemBatch> builder)
    {
        builder.ToTable("ItemBatch");
        
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        
        builder.Property(b => b.Quantity)
            .IsRequired();

        builder.Property(b => b.QuantitySold)
            .IsRequired();

        builder.Property(b => b.QuantityReturned)
            .IsRequired();

        builder.Property(b => b.StatusItemJewel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
        
        builder.HasOne(i => i.Batch)
            .WithMany(i => i.ItemBatches)
            .HasForeignKey(i => i.BatchId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(i => i.Jewel)
            .WithMany()
            .HasForeignKey(i => i.JewelId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(i => new { i.BatchId, i.JewelId }).IsUnique();
    }
}