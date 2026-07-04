using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkshopMS.Domain.Entities;

namespace WorkshopMS.Infrastructure.Persistence.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.Property(pc => pc.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(pc => pc.Name).IsUnique();
    }
}