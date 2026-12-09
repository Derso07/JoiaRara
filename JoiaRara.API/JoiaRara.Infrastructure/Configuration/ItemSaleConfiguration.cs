using JoiaRara.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JoiaRara.Infrastructure.Configuration;

public class ItemSaleConfiguration : IEntityTypeConfiguration<ItemSale>
{
    public void Configure(EntityTypeBuilder<ItemSale> builder)
    {
        builder.ToTable("ItemSale");
        
        builder.HasKey(i => i.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(i => i.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);
        
        builder.HasOne(i => i.ItemBatch)
            .WithMany()
            .HasForeignKey(i => i.ItemBatchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}