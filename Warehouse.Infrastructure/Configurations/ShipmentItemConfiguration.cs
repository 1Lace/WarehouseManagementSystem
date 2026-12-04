using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;

namespace Warehouse.Infrastructure.Configurations
{
    public class ShipmentItemConfiguration : IEntityTypeConfiguration<ShipmentItem>
    {
        public void Configure(EntityTypeBuilder<ShipmentItem> builder)
        {
            builder.ToTable("shipment_items");
            builder.HasKey(si => si.Id);
            builder.Property(si => si.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(si => si.ShipmentId).HasColumnName("shipment_id").IsRequired();
            builder.Property(si => si.ProductId).HasColumnName("product_id").IsRequired();
            builder.Property(si => si.Quantity).HasColumnName("quantity").HasPrecision(12, 3).IsRequired();
            builder.Property(si => si.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();

            builder.HasOne(si => si.Shipment).WithMany().HasForeignKey(si => si.ShipmentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(si => si.Product).WithMany().HasForeignKey(si => si.ProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}