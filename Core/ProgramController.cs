using System;
using System.Collections.Generic;
using System.Linq;
using InventoryBatchSystemKent.Models;
using InventoryBatchSystemKent.Services;

namespace InventoryBatchSystemKent.Core
{
    public class ProgramController
    {
        private FileRepository repository;
        private AuditLogger auditLogger;
        private ReportGenerator reportGenerator;
        private string dataFolder;
        private string logsFolder;

        public ProgramController(string dataFolder, string logsFolder)
        {
            this.dataFolder = dataFolder;
            this.logsFolder = logsFolder;
            this.repository = new FileRepository(dataFolder);
            this.auditLogger = new AuditLogger(logsFolder);
            this.reportGenerator = new ReportGenerator();
        }

        public void Initialize()
        {
            try
            {
                repository.Initialize();
                auditLogger.Log("SYSTEM", "Application started");
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Initialization failed: {ex.Message}");
                throw;
            }
        }

        public bool AddBatch(InventoryBatch batch)
        {
            try
            {
                ValidateBatch(batch);
                repository.SaveBatch(batch);
                auditLogger.Log("ADD", $"Record added: {batch.RecordId} ({batch.ProductName}, Batch: {batch.BatchCode})");
                return true;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Add failed: {ex.Message}");
                throw;
            }
        }

        public InventoryBatch GetBatchById(Guid id)
        {
            try
            {
                var batch = repository.GetBatchById(id);
                if (batch != null)
                    auditLogger.Log("READ", $"Record retrieved: {id}");
                return batch;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Read failed: {ex.Message}");
                throw;
            }
        }

        public List<InventoryBatch> GetAllBatches()
        {
            try
            {
                var batches = repository.GetAllActiveBatches();
                auditLogger.Log("READ", $"Retrieved all {batches.Count} active records");
                return batches;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Read all failed: {ex.Message}");
                throw;
            }
        }

        public List<InventoryBatch> GetInactiveBatches()
        {
            try
            {
                var batches = repository.GetAllBatches()
                    .Where(b => !b.IsActive)
                    .ToList();

                auditLogger.Log("READ", $"Retrieved all {batches.Count} inactive records");
                return batches;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Read inactive records failed: {ex.Message}");
                throw;
            }
        }

        public List<InventoryBatch> SearchByProductName(string productName)
        {
            try
            {
                var batches = repository.GetAllActiveBatches()
                    .Where(b => b.ProductName.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                auditLogger.Log("SEARCH", $"Search by product name '{productName}': {batches.Count} results");
                return batches;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Search failed: {ex.Message}");
                throw;
            }
        }

        public List<InventoryBatch> SearchByBatchCode(string batchCode)
        {
            try
            {
                var batches = repository.GetAllActiveBatches()
                    .Where(b => b.BatchCode.Contains(batchCode, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                auditLogger.Log("SEARCH", $"Search by batch code '{batchCode}': {batches.Count} results");
                return batches;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Search failed: {ex.Message}");
                throw;
            }
        }

        public bool UpdateBatch(InventoryBatch batch)
        {
            try
            {
                batch.UpdatedAt = DateTime.Now;
                ValidateBatch(batch);
                repository.SaveBatch(batch);
                auditLogger.Log("UPDATE", $"Record updated: {batch.RecordId}");
                return true;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Update failed: {ex.Message}");
                throw;
            }
        }

        public bool SoftDeleteBatch(Guid id)
        {
            try
            {
                var batch = repository.GetBatchById(id);
                if (batch == null)
                    throw new ArgumentException("Record not found.");

                repository.DeleteBatch(id, false);
                auditLogger.Log("DELETE", $"Record soft deleted: {id}");
                return true;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Soft delete failed: {ex.Message}");
                throw;
            }
        }

        public bool HardDeleteBatch(Guid id)
        {
            try
            {
                var batch = repository.GetBatchById(id);
                if (batch == null)
                    throw new ArgumentException("Record not found.");

                repository.DeleteBatch(id, true);
                auditLogger.Log("DELETE", $"Record hard deleted: {id}");
                return true;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Hard delete failed: {ex.Message}");
                throw;
            }
        }

        public bool RestoreBatch(Guid id)
        {
            try
            {
                var batch = repository.GetBatchById(id);
                if (batch == null)
                    throw new ArgumentException("Record not found.");

                if (batch.IsActive)
                    throw new ArgumentException("Record is already active.");

                batch.IsActive = true;
                batch.UpdatedAt = DateTime.Now;
                repository.SaveBatch(batch);
                auditLogger.Log("RESTORE", $"Record restored to active: {id}");
                return true;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Restore failed: {ex.Message}");
                throw;
            }
        }

        public string GenerateInventorySummary()
        {
            try
            {
                var batches = repository.GetAllBatches();
                string report = reportGenerator.GenerateInventorySummary(batches);
                auditLogger.Log("REPORT", "Inventory summary report generated");
                return report;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Report generation failed: {ex.Message}");
                throw;
            }
        }

        public string GenerateExpiringReport()
        {
            try
            {
                var batches = repository.GetAllBatches();
                string report = reportGenerator.GenerateExpiringReport(batches);
                auditLogger.Log("REPORT", "Expiring batches report generated");
                return report;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Report generation failed: {ex.Message}");
                throw;
            }
        }

        public string GenerateLowStockReport()
        {
            try
            {
                var batches = repository.GetAllBatches();
                string report = reportGenerator.GenerateLowStockReport(batches);
                auditLogger.Log("REPORT", "Low stock report generated");
                return report;
            }
            catch (Exception ex)
            {
                auditLogger.Log("ERROR", $"Report generation failed: {ex.Message}");
                throw;
            }
        }

        public List<AuditLog> GetAuditLogs()
        {
            try
            {
                return auditLogger.GetAllLogs();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Failed to retrieve audit logs: {ex.Message}");
                return new List<AuditLog>();
            }
        }

        private void ValidateBatch(InventoryBatch batch)
        {
            if (string.IsNullOrWhiteSpace(batch.ProductName))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(batch.BatchCode))
                throw new ArgumentException("Batch code is required.");

            if (batch.Quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (batch.UnitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative.");

            if (batch.ExpirationDate < DateTime.Today)
                throw new ArgumentException("Expiration date cannot be in the past.");
        }
    }
}
