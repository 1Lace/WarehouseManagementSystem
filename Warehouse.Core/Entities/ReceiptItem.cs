namespace Warehouse.Core.Entities
{
    public class ReceiptItem
    {
        public int Id { get; set; }
        public int ReceiptId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Навигационные свойства
        public Receipt? Receipt { get; set; }
        public Product? Product { get; set; }
    }
}