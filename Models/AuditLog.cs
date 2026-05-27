using System;

namespace InventoryBatchSystemKent.Models
{
    public class AuditLog
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Timestamp:yyyy-MM-dd HH:mm:ss}|{Action}|{Details}";
        }

        public static AuditLog FromString(string line)
        {
            var parts = line.Split('|', 3);
            if (parts.Length != 3) return null;

            return new AuditLog
            {
                Timestamp = DateTime.Parse(parts[0]),
                Action = parts[1],
                Details = parts[2]
            };
        }
    }
}
