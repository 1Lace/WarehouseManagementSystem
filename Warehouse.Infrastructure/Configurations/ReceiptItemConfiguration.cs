using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;

namespace Warehouse.Infrastructure.Configurations
{
    public class ReceiptItemConfiguration : IEntityTypeConfiguration<ReceiptItem>
    {
        public void Configure(EntityTypeBuilder<ReceiptItem> builder)
        {
            builder.ToTable("receipt_items");

            builder.HasKey(ri => ri.Id);

            builder.Property(ri => ri.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(ri => ri.ReceiptId)
                .HasColumnName("receipt_id")
                .IsRequired();

            builder.Property(ri => ri.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            builder.Property(ri => ri.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(ri => ri.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(12, 2)
                .IsRequired();

            // Связь с накладной: Каскадное удаление (если удалить накладную, удалятся и её строки)
            builder.HasOne(ri => ri.Receipt)
                .WithMany()
                .HasForeignKey(ri => ri.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь с товаром: Запрещаем удаление товара, если он есть в документах
            builder.HasOne(ri => ri.Product)
                .WithMany()
                .HasForeignKey(ri => ri.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}