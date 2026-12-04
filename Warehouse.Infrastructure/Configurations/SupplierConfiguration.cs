using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;

namespace Warehouse.Infrastructure.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("suppliers");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(s => s.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(s => s.ContactPerson)
                .HasColumnName("contact_person")
                .HasMaxLength(150);

            builder.Property(s => s.Phone)
                .HasColumnName("phone")
                .HasMaxLength(30);

            builder.Property(s => s.Email)
                .HasColumnName("email")
                .HasMaxLength(100);

            builder.Property(s => s.Address)
                .HasColumnName("address")
                .HasMaxLength(255);

            builder.Property(s => s.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            builder.Property(s => s.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}