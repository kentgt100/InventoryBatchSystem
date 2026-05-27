using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventoryBatchSystemKent.Models;

namespace InventoryBatchSystemKent.Services
{
    public class FileRepository
    {
        private string dataFolder;
        private string batchesFile;

        public FileRepository(string dataFolder)
        {
            this.dataFolder = dataFolder;
            this.batchesFile = Path.Combine(dataFolder, "batches.txt");
        }

        public void Initialize()
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            if (!File.Exists(batchesFile))
                File.CreateText(batchesFile).Dispose();
        }

        public void SaveBatch(InventoryBatch batch)
        {
            ValidateBatch(batch);
            batch.Checksum = ComputeChecksum(batch);
            
            var allBatches = LoadAllBatches();
            var existing = allBatches.FirstOrDefault(b => b.RecordId == batch.RecordId);
            
            if (existing != null)
            {
                allBatches.Remove(existing);
            }

            allBatches.Add(batch);
            WriteBatchesToFile(allBatches);
        }

        public InventoryBatch GetBatchById(Guid id)
        {
            var batches = LoadAllBatches();
            return batches.FirstOrDefault(b => b.RecordId == id);
        }

        public List<InventoryBatch> GetAllActiveBatches()
        {
            return LoadAllBatches().Where(b => b.IsActive).ToList();
        }

        public List<InventoryBatch> GetAllBatches()
        {
            return LoadAllBatches();
        }

        public void DeleteBatch(Guid id, bool hardDelete)
        {
            var batches = LoadAllBatches();
            var batch = batches.FirstOrDefault(b => b.RecordId == id);

            if (batch == null) return;

            if (hardDelete)
            {
                batches.Remove(batch);
            }
            else
            {
                batch.IsActive = false;
                batch.UpdatedAt = DateTime.Now;
            }

            WriteBatchesToFile(batches);
        }

        private List<InventoryBatch> LoadAllBatches()
        {
            var batches = new List<InventoryBatch>();

            if (!File.Exists(batchesFile)) return batches;

            var lines = File.ReadAllLines(batchesFile);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var batch = ParseBatchLine(line);
                if (batch != null)
                {
                    if (!VerifyChecksum(batch))
                    {
                        Console.WriteLine($"  Warning: Checksum mismatch for batch {batch.RecordId}");
                    }
                    batches.Add(batch);
                }
            }

            return batches;
        }

        private void WriteBatchesToFile(List<InventoryBatch> batches)
        {
            var lines = batches.Select(b => b.ToString()).ToList();
            File.WriteAllLines(batchesFile, lines);
        }

        private InventoryBatch ParseBatchLine(string line)
        {
            try
            {
                var parts = line.Split('|');
                if (parts.Length != 10) return null;

                return new InventoryBatch
                {
                    RecordId = Guid.Parse(parts[0]),
                    ProductName = parts[1],
                    BatchCode = parts[2],
                    Quantity = int.Parse(parts[3]),
                    UnitPrice = decimal.Parse(parts[4]),
                    ExpirationDate = DateTime.Parse(parts[5]),
                    CreatedAt = DateTime.Parse(parts[6]),
                    UpdatedAt = DateTime.Parse(parts[7]),
                    IsActive = bool.Parse(parts[8]),
                    Checksum = parts[9]
                };
            }
            catch
            {
                return null;
            }
        }

        private string ComputeChecksum(InventoryBatch batch)
        {
            string data = $"{batch.RecordId}{batch.ProductName}{batch.BatchCode}{batch.Quantity}{batch.UnitPrice}{batch.ExpirationDate}";
            
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }

        private bool VerifyChecksum(InventoryBatch batch)
        {
            string expectedChecksum = ComputeChecksum(batch);
            return expectedChecksum == batch.Checksum;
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
