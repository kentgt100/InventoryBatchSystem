using System;
using System.Collections.Generic;
using System.Linq;
using InventoryBatchSystemKent.Models;

namespace InventoryBatchSystemKent.Services
{
    public class ReportGenerator
    {
        public string GenerateInventorySummary(List<InventoryBatch> batches)
        {
            var activeBatches = batches.Where(b => b.IsActive).ToList();

            if (activeBatches.Count == 0)
                return "No active inventory records.";

            var summary = activeBatches
                .GroupBy(b => b.ProductName)
                .OrderByDescending(g => g.Sum(b => b.Quantity * b.UnitPrice))
                .ToList();

            var report = new System.Text.StringBuilder();
            report.AppendLine("\n===========================================================");
            report.AppendLine("           INVENTORY SUMMARY (BY PRODUCT)                 ");
            report.AppendLine("");
            report.AppendLine(String.Format(" {0,-20} {1,10} {2,15}        ", "Product", "Qty", "Total Value"));
            report.AppendLine("==============================================================");

            decimal totalInventoryValue = 0;

            foreach (var group in summary)
            {
                int totalQty = group.Sum(b => b.Quantity);
                decimal totalValue = group.Sum(b => b.Quantity * b.UnitPrice);
                totalInventoryValue += totalValue;

                report.AppendLine(String.Format("= {0,-20} {1,10} ₱{2,14:F2} =", 
                    group.Key.Length > 20 ? group.Key.Substring(0, 17) + "..." : group.Key,
                    totalQty,
                    totalValue));
            }

            report.AppendLine("=============================================================");
            report.AppendLine(String.Format("= {0,-20} {1,10} ₱{2,14:F2} =", "TOTAL", "", totalInventoryValue));
            report.AppendLine("===============================================================");

            return report.ToString();
        }

        public string GenerateExpiringReport(List<InventoryBatch> batches)
        {
            var activeBatches = batches.Where(b => b.IsActive).ToList();
            var expiringBatches = activeBatches
                .Where(b => b.ExpirationDate >= DateTime.Today && b.ExpirationDate <= DateTime.Today.AddDays(30))
                .OrderBy(b => b.ExpirationDate)
                .ToList();

            if (expiringBatches.Count == 0)
                return "No batches expiring in the next 30 days.";

            var report = new System.Text.StringBuilder();
            report.AppendLine("\n================================================================");
            report.AppendLine("=         EXPIRING BATCHES (NEXT 30 DAYS)                        =");
            report.AppendLine("=====================================================================");
            report.AppendLine(String.Format("= {0,-20} {1,-15} {2,-12}          =", "Product", "Exp Date", "Qty"));
            report.AppendLine("=========================================================================");

            foreach (var batch in expiringBatches)
            {
                report.AppendLine(String.Format("= {0,-20} {1,-15} {2,-12}          =", 
                    batch.ProductName.Length > 20 ? batch.ProductName.Substring(0, 17) + "..." : batch.ProductName,
                    batch.ExpirationDate.ToString("yyyy-MM-dd"),
                    batch.Quantity));
            }

            report.AppendLine("==========================================================");
            report.AppendLine($"\nTotal Expiring Batches: {expiringBatches.Count}");

            return report.ToString();
        }

        public string GenerateLowStockReport(List<InventoryBatch> batches)
        {
            var activeBatches = batches.Where(b => b.IsActive).ToList();
            var lowStockBatches = activeBatches
                .Where(b => b.Quantity < 50)
                .OrderBy(b => b.Quantity)
                .ToList();

            if (lowStockBatches.Count == 0)
                return "No low stock items.";

            var report = new System.Text.StringBuilder();
            report.AppendLine("\n=================================================================");
            report.AppendLine("=          LOW STOCK ITEMS (LESS THAN 50 UNITS)                  =");
            report.AppendLine("=================================================================");
            report.AppendLine(String.Format("= {0,-20} {1,-15} {2,-12}          =", "Product", "Batch Code", "Qty"));
            report.AppendLine("=================================================================");
            foreach (var batch in lowStockBatches)
            {
                report.AppendLine(String.Format("= {0,-20} {1,-15} {2,-12}          =", 
                    batch.ProductName.Length > 20 ? batch.ProductName.Substring(0, 17) + "..." : batch.ProductName,
                    batch.BatchCode.Length > 15 ? batch.BatchCode.Substring(0, 12) + "..." : batch.BatchCode,
                    batch.Quantity));
            }

            report.AppendLine("=================================================================");
            report.AppendLine($"\nTotal Low Stock Items: {lowStockBatches.Count}");

            return report.ToString();
        }
    }
}
