namespace Warehouse.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Знак ? означает, что описание может быть null в базе
        public string? Description { get; set; }
    }
}
