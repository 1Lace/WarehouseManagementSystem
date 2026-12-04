using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Core.Entities
{
    public class Shipment
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int WarehouseId { get; set; }
        public int UserId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public ReceiptStatus Status { get; set; } // Используем то же перечисление
        public decimal TotalAmount { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PostedAt { get; set; }

        // Навигационные свойства
        public Customer? Customer { get; set; }
        public WarehouseEntity? Warehouse { get; set; }
        public User? User { get; set; }
    }
}