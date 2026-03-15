using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;
using HardCarryLedger.UI.Models;

namespace HardCarryLedger.UI.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;
        private const string DbFileName = "ledger.db";

        public DatabaseContext()
        {
            _connectionString = $"Data Source={DbFileName};";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                
                // Ledger Table
                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS ledger_entries (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        nickname TEXT NOT NULL,
                        type TEXT NOT NULL,
                        original_amount INTEGER,
                        fee INTEGER,
                        fine INTEGER,
                        settlement_amount INTEGER,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                ");

                // Audit Logs Table
                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS audit_logs (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        action TEXT NOT NULL,
                        details TEXT NOT NULL,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                ");
            }
        }

        public IEnumerable<LedgerEntry> GetLedgerEntries()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.Query<LedgerEntry>(@"
                    SELECT 
                        id as Id, nickname as Nickname, type as Type, 
                        original_amount as OriginalAmount, fee as Fee, 
                        fine as Fine, settlement_amount as SettlementAmount, 
                        created_at as CreatedAt 
                    FROM ledger_entries 
                    ORDER BY created_at DESC
                ");
            }
        }

        public void AddLedgerEntry(LedgerEntry entry)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Execute(@"
                    INSERT INTO ledger_entries (nickname, type, original_amount, fee, fine, settlement_amount)
                    VALUES (@Nickname, @Type, @OriginalAmount, @Fee, @Fine, @SettlementAmount)
                ", entry);

                LogAction("추가", $"{entry.Nickname} ({entry.Type}): {entry.OriginalAmount}원 장부 추가");
            }
        }

        public void LogAction(string action, string details)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Execute(@"
                    INSERT INTO audit_logs (action, details)
                    VALUES (@action, @details)
                ", new { action, details });
            }
        }

        public IEnumerable<AuditLog> GetAuditLogs()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.Query<AuditLog>("SELECT * FROM audit_logs ORDER BY created_at DESC");
            }
        }
    }
}
