using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse; // Алиас для избежания конфликта

namespace Warehouse.Infrastructure.Configurations
{
    public class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
    {
        public void Configure(EntityTypeBuilder<StockBalance> builder)
        {
            builder.ToTable("stock_balances");

            builder.HasKey(sb => sb.Id);

            builder.Property(sb => sb.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(sb => sb.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            builder.Property(sb => sb.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            builder.Property(sb => sb.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(12, 3)
                .HasDefaultValue(0.000m);

            builder.Property(sb => sb.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAddOrUpdate(); // Учитываем "on update CURRENT_TIMESTAMP"

            // Связи
            builder.HasOne(sb => sb.Product)
                .WithMany()
                .HasForeignKey(sb => sb.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sb => sb.Warehouse)
                .WithMany()
                .HasForeignKey(sb => sb.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}