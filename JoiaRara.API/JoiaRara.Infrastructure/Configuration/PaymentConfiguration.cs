using JoiaRara.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JoiaRara.Infrastructure.Configuration;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payment");
        
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        
        builder.Property(b => b.AmountPaid)
            .IsRequired()
            .HasPrecision(18, 2);
        
        builder.Property(b => b.PaymentMethod)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(b => b.PaymentDate)
            .IsRequired()
            .HasColumnType("datetime2");
        
        builder.HasOne(b => b.Sale)
            .WithMany(s => s.Payments)
            .HasForeignKey(b => b.SaleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}