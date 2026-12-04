namespace Warehouse.Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int CategoryId { get; set; }
        public int UnitId { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Навигационные свойства для связей
        public Category? Category { get; set; }
        public Unit? Unit { get; set; }
    }
}