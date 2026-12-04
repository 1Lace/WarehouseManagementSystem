using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Infrastructure.Configurations
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<WarehouseEntity>
    {
        public void Configure(EntityTypeBuilder<WarehouseEntity> builder)
        {
            builder.ToTable("warehouses");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(w => w.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(w => w.Address)
                .HasColumnName("address")
                .HasMaxLength(255);

            builder.Property(w => w.Description)
                .HasColumnName("description")
                .HasColumnType("text");

            builder.Property(w => w.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            builder.Property(w => w.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}