using System;
using System.Collections.Generic;
using System.Linq;
using InventoryBatchSystemKent.Core;
using InventoryBatchSystemKent.Services;
using InventoryBatchSystemKent.Models;

class Program
{
    private static string dataFolder = "data";
    private static string logsFolder = "logs";
    private static ProgramController controller;

    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("========================================");
            Console.WriteLine("== Kent's Inventory Batch Management System  ==");
            Console.WriteLine("=========================================\n");

            controller = new ProgramController(dataFolder, logsFolder);
            controller.Initialize();

            RunMenuLoop();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n Fatal Error: {ex.Message}");
        }
    }

    static void RunMenuLoop()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n============== MAIN MENU ==============");
            Console.WriteLine(" 1. Add Record                        ");
            Console.WriteLine(" 2. View Records                      ");
            Console.WriteLine(" 3. Update Record                     ");
            Console.WriteLine(" 4. Soft Delete Record                ");
            Console.WriteLine(" 5. Hard Delete Record                ");
            Console.WriteLine(" 6. Generate Report                   ");
            Console.WriteLine(" 7. View Audit Log                    ");
            Console.WriteLine(" 8. View Inactive Records             ");
            Console.WriteLine(" 9. Restore Record                    ");
            Console.WriteLine(" 10. Exit                             ");
            Console.WriteLine("=====================================");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            try
            {
                switch (choice)
                {
                    case "1":
                        AddRecord();
                        break;
                    case "2":
                        ViewRecords();
                        break;
                    case "3":
                        UpdateRecord();
                        break;
                    case "4":
                        SoftDeleteRecord();
                        break;
                    case "5":
                        HardDeleteRecord();
                        break;
                    case "6":
                        GenerateReport();
                        break;
                    case "7":
                        ViewAuditLog();
                        break;
                    case "8":
                        ViewInactiveRecords();
                        break;
                    case "9":
                        RestoreRecord();
                        break;
                    case "10":
                        running = false;
                        Console.WriteLine("\n✓ Goodbye!");
                        break;
                    default:
                        Console.WriteLine(" Invalid option. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n  Error: {ex.Message}");
            }
        }
    }

    static void AddRecord()
    {
        Console.WriteLine("\n─── ADD NEW INVENTORY BATCH ───");

        Console.Write("Product Name: ");
        string productName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Batch Code: ");
        string batchCode = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int quantity) || quantity <= 0)
        {
            Console.WriteLine(" Invalid quantity. Must be a positive number.");
            return;
        }

        Console.Write("Unit Price: ");
        if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal unitPrice) || unitPrice < 0)
        {
            Console.WriteLine(" Invalid price. Must be a non-negative number.");
            return;
        }

        Console.Write("Expiration Date (yyyy-MM-dd): ");
        if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime expirationDate))
        {
            Console.WriteLine(" Invalid date format.");
            return;
        }

        var batch = new InventoryBatch
        {
            ProductName = productName,
            BatchCode = batchCode,
            Quantity = quantity,
            UnitPrice = unitPrice,
            ExpirationDate = expirationDate
        };

        if (controller.AddBatch(batch))
        {
            Console.WriteLine("✓ Record added successfully!");
        }
        else
        {
            Console.WriteLine(" Failed to add record.");
        }
    }

    static void ViewRecords()
    {
        Console.WriteLine("\n─── VIEW RECORDS ───");
        Console.WriteLine("1. View All");
        Console.WriteLine("2. Search by Product Name");
        Console.WriteLine("3. Search by Batch Code");
        Console.Write("Select: ");

        string choice = Console.ReadLine()?.Trim() ?? "";

        List<InventoryBatch> records = new();

        switch (choice)
        {
            case "1":
                records = controller.GetAllBatches();
                break;
            case "2":
                Console.Write("Product Name: ");
                string productName = Console.ReadLine()?.Trim() ?? "";
                records = controller.SearchByProductName(productName);
                break;
            case "3":
                Console.Write("Batch Code: ");
                string batchCode = Console.ReadLine()?.Trim() ?? "";
                records = controller.SearchByBatchCode(batchCode);
                break;
            default:
                Console.WriteLine(" Invalid option.");
                return;
        }

        if (records.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }

        DisplayRecords(records);
    }

    static void UpdateRecord()
    {
        Console.WriteLine("\n─── UPDATE RECORD ───");
        Console.Write("Enter Record ID: ");

        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out Guid recordId))
        {
            Console.WriteLine(" Invalid ID format.");
            return;
        }

        var batch = controller.GetBatchById(recordId);
        if (batch == null)
        {
            Console.WriteLine(" Record not found.");
            return;
        }

        Console.WriteLine("\nCurrent Data:");
        DisplayRecord(batch);

        Console.WriteLine("\nUpdate options:");
        Console.WriteLine("1. Product Name");
        Console.WriteLine("2. Batch Code");
        Console.WriteLine("3. Quantity");
        Console.WriteLine("4. Unit Price");
        Console.WriteLine("5. Expiration Date");
        Console.Write("Select field to update: ");

        string choice = Console.ReadLine()?.Trim() ?? "";

        try
        {
            switch (choice)
            {
                case "1":
                    Console.Write("New Product Name: ");
                    batch.ProductName = Console.ReadLine()?.Trim() ?? batch.ProductName;
                    break;
                case "2":
                    Console.Write("New Batch Code: ");
                    batch.BatchCode = Console.ReadLine()?.Trim() ?? batch.BatchCode;
                    break;
                case "3":
                    Console.Write("New Quantity: ");
                    if (int.TryParse(Console.ReadLine()?.Trim(), out int qty) && qty > 0)
                        batch.Quantity = qty;
                    else
                        throw new ArgumentException("Invalid quantity.");
                    break;
                case "4":
                    Console.Write("New Unit Price: ");
                    if (decimal.TryParse(Console.ReadLine()?.Trim(), out decimal price) && price >= 0)
                        batch.UnitPrice = price;
                    else
                        throw new ArgumentException("Invalid price.");
                    break;
                case "5":
                    Console.Write("New Expiration Date (yyyy-MM-dd): ");
                    if (DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime expDate))
                        batch.ExpirationDate = expDate;
                    else
                        throw new ArgumentException("Invalid date format.");
                    break;
                default:
                    Console.WriteLine(" Invalid option.");
                    return;
            }

            if (controller.UpdateBatch(batch))
            {
                Console.WriteLine(" Record updated successfully!");
            }
            else
            {
                Console.WriteLine(" Failed to update record.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error: {ex.Message}");
        }
    }

    static void SoftDeleteRecord()
    {
        Console.WriteLine("\n─── SOFT DELETE RECORD ───");
        Console.Write("Enter Record ID: ");

        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out Guid recordId))
        {
            Console.WriteLine(" Invalid ID format.");
            return;
        }

        if (controller.SoftDeleteBatch(recordId))
        {
            Console.WriteLine(" Record marked as inactive.");
        }
        else
        {
            Console.WriteLine(" Failed to delete record.");
        }
    }

    static void HardDeleteRecord()
    {
        Console.WriteLine("\n─── HARD DELETE RECORD ───");
        Console.Write("Enter Record ID: ");

        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out Guid recordId))
        {
            Console.WriteLine(" Invalid ID format.");
            return;
        }

        Console.Write("  This will permanently delete the record. Continue? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        if (controller.HardDeleteBatch(recordId))
        {
            Console.WriteLine(" Record permanently deleted.");
        }
        else
        {
            Console.WriteLine(" Failed to delete record.");
        }
    }

    static void GenerateReport()
    {
        Console.WriteLine("\n─── GENERATE REPORT ───");
        Console.WriteLine("1. Inventory Summary (Total Value by Product)");
        Console.WriteLine("2. Expiring Soon (Next 30 days)");
        Console.WriteLine("3. Low Stock Items (Less than 50 units)");
        Console.Write("Select report type: ");

        string choice = Console.ReadLine()?.Trim() ?? "";

        try
        {
            string report = choice switch
            {
                "1" => controller.GenerateInventorySummary(),
                "2" => controller.GenerateExpiringReport(),
                "3" => controller.GenerateLowStockReport(),
                _ => throw new ArgumentException("Invalid report type.")
            };

            Console.WriteLine("\n" + report);
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error: {ex.Message}");
        }
    }

    static void ViewAuditLog()
    {
        Console.WriteLine("\n─── AUDIT LOG ───");
        var logs = controller.GetAuditLogs();

        if (logs.Count == 0)
        {
            Console.WriteLine("No audit logs found.");
            return;
        }

        foreach (var log in logs.TakeLast(50))
        {
            Console.WriteLine($"[{log.Timestamp}] {log.Action}: {log.Details}");
        }

        Console.WriteLine($"\n(Showing last 50 entries)");
    }

    static void ViewInactiveRecords()
    {
        Console.WriteLine("\n─── VIEW INACTIVE RECORDS ───");
        var inactiveRecords = controller.GetInactiveBatches();

        if (inactiveRecords.Count == 0)
        {
            Console.WriteLine("No inactive records found.");
            return;
        }

        Console.WriteLine($"\nFound {inactiveRecords.Count} inactive record(s):\n");
        DisplayRecords(inactiveRecords);
    }

    static void RestoreRecord()
    {
        Console.WriteLine("\n─── RESTORE RECORD ───");
        Console.Write("Enter Inactive Record ID: ");

        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out Guid recordId))
        {
            Console.WriteLine(" Invalid ID format.");
            return;
        }

        var batch = controller.GetBatchById(recordId);
        if (batch == null)
        {
            Console.WriteLine(" Record not found.");
            return;
        }

        if (batch.IsActive)
        {
            Console.WriteLine("  This record is already active.");
            return;
        }

        Console.WriteLine("\nCurrent Data:");
        DisplayRecord(batch);

        Console.Write("\n Restore this record to active status? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        if (controller.RestoreBatch(recordId))
        {
            Console.WriteLine(" Record restored to active status!");
        }
        else
        {
            Console.WriteLine(" Failed to restore record.");
        }
    }

    static void DisplayRecords(List<InventoryBatch> records)
    {
        Console.WriteLine("\n==================================================================================");
        Console.WriteLine("= INVENTORY BATCHES                                                          =");
        Console.WriteLine("===================================================================================");

        foreach (var record in records)
        {
            DisplayRecord(record);
        }

        Console.WriteLine("=================================================================================");
    }

    static void DisplayRecord(InventoryBatch batch)
    {
        string status = batch.IsActive ? "Active" : "Inactive";
        decimal totalValue = batch.Quantity * batch.UnitPrice;

        Console.WriteLine($"\n=============================================");
        Console.WriteLine($" ID: {batch.RecordId}");
        Console.WriteLine($" Product: {batch.ProductName}");
        Console.WriteLine($" Batch Code: {batch.BatchCode}");
        Console.WriteLine($" Quantity: {batch.Quantity} units");
        Console.WriteLine($" Unit Price: Php {batch.UnitPrice:F2}");
        Console.WriteLine($" Total Value: Php {totalValue:F2}");
        Console.WriteLine($" Expiration: {batch.ExpirationDate:yyyy-MM-dd}");
        Console.WriteLine($" Status: {status}");
        Console.WriteLine($" Created: {batch.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($" Updated: {batch.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"============================================="); 
    }
}
