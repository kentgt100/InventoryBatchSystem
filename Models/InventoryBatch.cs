using System;

namespace InventoryBatchSystemKent.Models
{
    public class InventoryBatch
    {
        public Guid RecordId { get; set; } = Guid.NewGuid();
        public string ProductName { get; set; } = string.Empty;
        public string BatchCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public string Checksum { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{RecordId}|{ProductName}|{BatchCode}|{Quantity}|{UnitPrice}|{ExpirationDate:yyyy-MM-dd}|{CreatedAt:yyyy-MM-dd HH:mm:ss}|{UpdatedAt:yyyy-MM-dd HH:mm:ss}|{IsActive}|{Checksum}";
        }
    }
}
