using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Infrastructure.Configurations
{
    public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            builder.ToTable("shipments");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(s => s.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            builder.Property(s => s.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            builder.Property(s => s.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.Property(s => s.DocumentNumber)
                .HasColumnName("document_number")
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(s => s.DocumentNumber)
                .IsUnique();

            builder.Property(s => s.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasDefaultValue(ReceiptStatus.Draft);

            builder.Property(s => s.TotalAmount)
                .HasColumnName("total_amount")
                .HasPrecision(14, 2)
                .HasDefaultValue(0.00m);

            builder.Property(s => s.Comment)
                .HasColumnName("comment")
                .HasColumnType("text");

            builder.Property(s => s.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(s => s.PostedAt)
                .HasColumnName("posted_at");

            // Связи
            builder.HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Warehouse)
                .WithMany()
                .HasForeignKey(s => s.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}