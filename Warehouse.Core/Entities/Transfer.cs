using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Core.Entities
{
    public class Transfer
    {
        public int Id { get; set; }
        public int SourceWarehouseId { get; set; }
        public int DestinationWarehouseId { get; set; }
        public int UserId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public ReceiptStatus Status { get; set; } // Используем тот же enum
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PostedAt { get; set; }

        public WarehouseEntity? SourceWarehouse { get; set; }
        public WarehouseEntity? DestinationWarehouse { get; set; }
        public User? User { get; set; }
    }
}