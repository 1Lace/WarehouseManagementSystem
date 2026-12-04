namespace Warehouse.Core.Entities
{
    public class ShipmentItem
    {
        public int Id { get; set; }
        public int ShipmentId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Shipment? Shipment { get; set; }
        public Product? Product { get; set; }
    }
}