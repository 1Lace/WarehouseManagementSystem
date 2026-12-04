using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Core.Entities;

namespace Warehouse.Infrastructure.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // Указываем имя таблицы в базе данных
            builder.ToTable("roles");

            // Настраиваем первичный ключ
            builder.HasKey(r => r.Id);

            // Настраиваем колонку id (в базе она auto_increment)
            builder.Property(r => r.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd(); // Говорим EF Core, что значение генерируется базой

            // Настраиваем колонку name
            builder.Property(r => r.Name)
                .HasColumnName("name")
                .HasMaxLength(50) // varchar(50)
                .IsRequired();    // Null = NO

            // Настраиваем уникальный индекс (UNI в базе)
            builder.HasIndex(r => r.Name)
                .IsUnique();
        }
    }
}