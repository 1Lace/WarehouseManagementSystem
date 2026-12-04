using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Infrastructure.Configurations
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
    {
        public void Configure(EntityTypeBuilder<StockMovement> builder)
        {
            builder.ToTable("stock_movements");
            builder.HasKey(sm => sm.Id);

            // ID имеет тип bigint
            builder.Property(sm => sm.Id).HasColumnName("id").ValueGeneratedOnAdd();

            builder.Property(sm => sm.ProductId).HasColumnName("product_id").IsRequired();
            builder.Property(sm => sm.WarehouseId).HasColumnName("warehouse_id").IsRequired();
            builder.Property(sm => sm.UserId).HasColumnName("user_id").IsRequired();

            // Настройка enum движения
            builder.Property(sm => sm.MovementType).HasColumnName("movement_type").HasConversion<string>().IsRequired();

            builder.Property(sm => sm.Quantity).HasColumnName("quantity").HasPrecision(12, 3).IsRequired();

            // Полиморфная ссылка
            builder.Property(sm => sm.ReferenceType).HasColumnName("reference_type").HasMaxLength(30).IsRequired();
            builder.Property(sm => sm.ReferenceId).HasColumnName("reference_id").IsRequired();

            builder.Property(sm => sm.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(sm => sm.Product).WithMany().HasForeignKey(sm => sm.ProductId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(sm => sm.Warehouse).WithMany().HasForeignKey(sm => sm.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(sm => sm.User).WithMany().HasForeignKey(sm => sm.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}