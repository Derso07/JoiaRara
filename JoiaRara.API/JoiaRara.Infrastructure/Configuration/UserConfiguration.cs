using JoiaRara.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JoiaRara.Infrastructure.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");
        
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(b => b.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(b => b.Cpf)
            .IsRequired()
            .HasMaxLength(16);

        builder.Property(b => b.StatusUser)
            .HasConversion<string>();
        
        builder.HasIndex(b => b.Email).IsUnique();
        builder.HasIndex(b => b.Cpf).IsUnique();
    }
}