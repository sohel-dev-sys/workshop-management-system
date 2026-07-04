using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkshopMS.Domain.Entities;

namespace WorkshopMS.Infrastructure.Persistence.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.Property(v => v.VehicleNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(v => v.VehicleNumber)
            .IsUnique();

        builder.Property(v => v.VehicleType).HasMaxLength(50);
        builder.Property(v => v.Company).HasMaxLength(50);
        builder.Property(v => v.Model).HasMaxLength(50);
        builder.Property(v => v.Color).HasMaxLength(30);
        builder.Property(v => v.EngineNumber).HasMaxLength(50);
        builder.Property(v => v.ChassisNumber).HasMaxLength(50);
    }
}