using System.Globalization;
using Microsoft.Data.Sqlite;

namespace payrollfinals.Data
{
    public static class Database
    {
        public static string ConnectionString
        {
            get
            {
                string appDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string dbFolder = Path.Combine(appDataFolder, "PayrollFinals");

                if (!Directory.Exists(dbFolder))
                    Directory.CreateDirectory(dbFolder);

                var builder = new SqliteConnectionStringBuilder
                {
                    DataSource = Path.Combine(dbFolder, "westbridge.db"),
                    ForeignKeys = true   // sinusunod ang FOREIGN KEY
                };
                return builder.ToString();
            }
        }

        public static void Initialize()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            // ---------- Mga table (para sa bagong database) ----------
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Employees (
                        Id TEXT PRIMARY KEY,
                        Name TEXT NOT NULL,
                        Position TEXT,
                        Department TEXT,
                        DailyRate REAL NOT NULL,
                        Birthday TEXT,
                        DateHired TEXT,
                        Username TEXT,
                        PasswordHash TEXT,
                        ResumePath TEXT,
                        PsaPath TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Attendance (
                        Id TEXT PRIMARY KEY,
                        EmployeeId TEXT NOT NULL,
                        WorkDate TEXT NOT NULL,
                        TimeIn TEXT,
                        TimeOut TEXT,
                        UNIQUE (EmployeeId, WorkDate),
                        FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
                    );";
                cmd.ExecuteNonQuery();
            }

            // ---------- Mga dagdag na column (ligtas sa lumang database) ----------
            // Employees
            AddColumnIfMissing(conn, "Employees", "PhotoPath", "TEXT");
            AddColumnIfMissing(conn, "Employees", "Role", "TEXT NOT NULL DEFAULT 'employee'");  // admin o employee
            AddColumnIfMissing(conn, "Employees", "IsActive", "INTEGER NOT NULL DEFAULT 1");    // 1 = aktibo, 0 = hindi na
            AddColumnIfMissing(conn, "Employees", "CreatedAt", "TEXT NOT NULL DEFAULT ''");
            AddColumnIfMissing(conn, "Employees", "UpdatedAt", "TEXT NOT NULL DEFAULT ''");

            // Attendance
            AddColumnIfMissing(conn, "Attendance", "Source", "TEXT NOT NULL DEFAULT 'desktop'"); // desktop o web
            AddColumnIfMissing(conn, "Attendance", "CreatedAt", "TEXT NOT NULL DEFAULT ''");
            AddColumnIfMissing(conn, "Attendance", "UpdatedAt", "TEXT NOT NULL DEFAULT ''");

            // Punan ang mga lumang hilera na walang petsa
            string now = ToDb(DateTime.Now);
            using (var fill = conn.CreateCommand())
            {
                fill.CommandText = @"
                    UPDATE Employees  SET CreatedAt = $now WHERE CreatedAt = '';
                    UPDATE Employees  SET UpdatedAt = $now WHERE UpdatedAt = '';
                    UPDATE Attendance SET CreatedAt = $now WHERE CreatedAt = '';
                    UPDATE Attendance SET UpdatedAt = $now WHERE UpdatedAt = '';";
                fill.Parameters.AddWithValue("$now", now);
                fill.ExecuteNonQuery();
            }

            // ---------- Mga index ----------
            using (var idx = conn.CreateCommand())
            {
                idx.CommandText = @"
                    CREATE UNIQUE INDEX IF NOT EXISTS IX_Employees_Username
                        ON Employees(Username) WHERE Username <> '';
                    CREATE INDEX IF NOT EXISTS IX_Attendance_Date ON Attendance(WorkDate);";
                idx.ExecuteNonQuery();
            }
        }

        // Nagdaragdag ng column kung wala pa
        private static void AddColumnIfMissing(
            SqliteConnection conn, string table, string column, string definition)
        {
            using var check = conn.CreateCommand();
            check.CommandText =
                $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = '{column}'";

            if (Convert.ToInt64(check.ExecuteScalar()) > 0) return;

            using var alter = conn.CreateCommand();
            alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition}";
            alter.ExecuteNonQuery();
        }

        // Pagsusulat at pagbasa ng petsa (hindi nagbabago kahit anong wika ng computer)
        public static string ToDb(DateTime value) =>
            value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        public static string ToDbDate(DateTime value) =>
            value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static DateTime FromDb(string value) =>
            DateTime.Parse(value, CultureInfo.InvariantCulture);
    }
}