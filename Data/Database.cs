using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;


namespace ExpenseTracker.Data
{
    public class Database
    {
        private readonly string connectionString = "Data Source=expenses.db;Version=3;";

        public void Initialize()
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Expenses (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Amount REAL,
                            Category TEXT,
                            Date TEXT,
                            Notes TEXT)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}

