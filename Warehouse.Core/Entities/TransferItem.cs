namespace Warehouse.Core.Entities
{
    public class TransferItem
    {
        public int Id { get; set; }
        public int TransferId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        public Transfer? Transfer { get; set; }
        public Product? Product { get; set; }
    }
}