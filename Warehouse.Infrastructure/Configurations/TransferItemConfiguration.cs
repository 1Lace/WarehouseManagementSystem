using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;

namespace Warehouse.Infrastructure.Configurations
{
    public class TransferItemConfiguration : IEntityTypeConfiguration<TransferItem>
    {
        public void Configure(EntityTypeBuilder<TransferItem> builder)
        {
            builder.ToTable("transfer_items");
            builder.HasKey(ti => ti.Id);
            builder.Property(ti => ti.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(ti => ti.TransferId).HasColumnName("transfer_id").IsRequired();
            builder.Property(ti => ti.ProductId).HasColumnName("product_id").IsRequired();
            builder.Property(ti => ti.Quantity).HasColumnName("quantity").HasPrecision(12, 3).IsRequired();

            builder.HasOne(ti => ti.Transfer).WithMany().HasForeignKey(ti => ti.TransferId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(ti => ti.Product).WithMany().HasForeignKey(ti => ti.ProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}