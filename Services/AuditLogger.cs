using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using InventoryBatchSystemKent.Models;

namespace InventoryBatchSystemKent.Services
{
    public class AuditLogger
    {
        private string auditFile;

        public AuditLogger(string logsFolder)
        {
            if (!Directory.Exists(logsFolder))
                Directory.CreateDirectory(logsFolder);

            auditFile = Path.Combine(logsFolder, "audit.log");

            if (!File.Exists(auditFile))
                File.CreateText(auditFile).Dispose();
        }

        public void Log(string action, string details)
        {
            try
            {
                var log = new AuditLog
                {
                    Timestamp = DateTime.Now,
                    Action = action,
                    Details = details
                };

                File.AppendAllText(auditFile, log.ToString() + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Failed to write audit log: {ex.Message}");
            }
        }

        public List<AuditLog> GetAllLogs()
        {
            var logs = new List<AuditLog>();

            if (!File.Exists(auditFile)) return logs;

            var lines = File.ReadAllLines(auditFile);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var log = AuditLog.FromString(line);
                if (log != null)
                    logs.Add(log);
            }

            return logs;
        }
    }
}
