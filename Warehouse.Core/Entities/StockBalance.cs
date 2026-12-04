using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Core.Entities
{
    public class StockBalance
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Навигационные свойства
        public Product? Product { get; set; }
        public WarehouseEntity? Warehouse { get; set; } // Используем алиас
    }
}