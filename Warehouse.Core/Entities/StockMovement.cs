using WarehouseEntity = Warehouse.Core.Entities.Warehouse;

namespace Warehouse.Core.Entities
{
    public class StockMovement
    {
        public long Id { get; set; } // bigint в базе!
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int UserId { get; set; }
        public StockMovementType MovementType { get; set; }
        public decimal Quantity { get; set; }
        public string ReferenceType { get; set; } = string.Empty;
        public int ReferenceId { get; set; }
        public DateTime CreatedAt { get; set; }

        public Product? Product { get; set; }
        public WarehouseEntity? Warehouse { get; set; }
        public User? User { get; set; }
    }
}