using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;
using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Infrastructure.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable("receipts");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.SupplierId)
                .HasColumnName("supplier_id")
                .IsRequired();

            builder.Property(r => r.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            builder.Property(r => r.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.Property(r => r.DocumentNumber)
                .HasColumnName("document_number")
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(r => r.DocumentNumber)
                .IsUnique();

            // Настройка enum. EF Core по умолчанию сохранит его как int (0, 1, 2).
            // Но так как в базе у нас enum со строками, мы говорим EF Core:
            builder.Property(r => r.Status)
                .HasColumnName("status")
                .HasConversion<string>() // Сохраняем как строку
                .HasDefaultValue(ReceiptStatus.Draft); // В базе Default = 'Draft'

            builder.Property(r => r.TotalAmount)
                .HasColumnName("total_amount")
                .HasPrecision(14, 2)
                .HasDefaultValue(0.00m);

            builder.Property(r => r.Comment)
                .HasColumnName("comment")
                .HasColumnType("text");

            builder.Property(r => r.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(r => r.PostedAt)
                .HasColumnName("posted_at");
            // Здесь не ставим IsRequired(), так как поле может быть NULL

            // Связи
            builder.HasOne(r => r.Supplier)
                .WithMany()
                .HasForeignKey(r => r.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Warehouse)
                .WithMany()
                .HasForeignKey(r => r.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}