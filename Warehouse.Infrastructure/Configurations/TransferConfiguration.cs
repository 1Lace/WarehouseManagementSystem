using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Infrastructure.Configurations
{
    public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
    {
        public void Configure(EntityTypeBuilder<Transfer> builder)
        {
            builder.ToTable("transfers");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(t => t.SourceWarehouseId).HasColumnName("source_warehouse_id").IsRequired();
            builder.Property(t => t.DestinationWarehouseId).HasColumnName("destination_warehouse_id").IsRequired();
            builder.Property(t => t.UserId).HasColumnName("user_id").IsRequired();
            builder.Property(t => t.DocumentNumber).HasColumnName("document_number").HasMaxLength(50).IsRequired();
            builder.HasIndex(t => t.DocumentNumber).IsUnique();

            builder.Property(t => t.Status).HasColumnName("status").HasConversion<string>().HasDefaultValue(ReceiptStatus.Draft);
            builder.Property(t => t.Comment).HasColumnName("comment").HasColumnType("text");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(t => t.PostedAt).HasColumnName("posted_at");

            builder.HasOne(t => t.SourceWarehouse).WithMany().HasForeignKey(t => t.SourceWarehouseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.DestinationWarehouse).WithMany().HasForeignKey(t => t.DestinationWarehouseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}