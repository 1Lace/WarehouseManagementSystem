using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Core.Entities
{
    public class Receipt
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int WarehouseId { get; set; }
        public int UserId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public ReceiptStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PostedAt { get; set; } // Может быть null, если документ не проведён

        // Навигационные свойства
        public Supplier? Supplier { get; set; }
        public WarehouseEntity? Warehouse { get; set; }
        public User? User { get; set; }
    }
}