using Microsoft.Data.Sqlite;
using payrollfinals.Models;

namespace payrollfinals.Data
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private const string SelectColumns =
            "Id, Name, Position, Department, DailyRate, Birthday, DateHired, " +
            "Username, PasswordHash, ResumePath, PsaPath, PhotoPath";

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();

            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT " + SelectColumns + " FROM Employees ORDER BY Name";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(ReadEmployee(reader));

            return list;
        }

        public Employee? GetById(string id)
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT " + SelectColumns + " FROM Employees WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? ReadEmployee(reader) : null;
        }

        public void Add(Employee emp, string password)
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Employees
                    (Id, Name, Position, Department, DailyRate, Birthday, DateHired,
                     Username, PasswordHash, ResumePath, PsaPath, PhotoPath,
                     CreatedAt, UpdatedAt)
                VALUES
                    ($id, $name, $pos, $dept, $rate, $birthday, $hired,
                     $username, $hash, $resume, $psa, $photo,
                     $now, $now)";
            FillParameters(cmd, emp);
            cmd.ExecuteNonQuery();
        }

        public void Update(Employee emp, string? password = null)
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Employees SET
                    Name = $name, Position = $pos, Department = $dept, DailyRate = $rate,
                    Birthday = $birthday, DateHired = $hired, Username = $username,
                    PasswordHash = $hash, ResumePath = $resume, PsaPath = $psa,
                    PhotoPath = $photo, UpdatedAt = $now
                WHERE Id = $id";
            FillParameters(cmd, emp);
            cmd.ExecuteNonQuery();
        }

        // Binubura rin ang attendance ng empleyado
        public void Delete(string id)
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                DELETE FROM Attendance WHERE EmployeeId = $id;
                DELETE FROM Employees WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // Tinitingnan kung may gumagamit na ng account name na ito
        public bool UsernameExists(string username, string? exceptEmployeeId = null)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;

            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT COUNT(1) FROM Employees WHERE Username = $u COLLATE NOCASE AND Id <> $except";
            cmd.Parameters.AddWithValue("$u", username.Trim());
            cmd.Parameters.AddWithValue("$except", exceptEmployeeId ?? "");

            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        // ---------- Mga katulong ----------
        private static string Str(SqliteDataReader r, int i) =>
            r.IsDBNull(i) ? "" : r.GetString(i);

        private static Employee ReadEmployee(SqliteDataReader r)
        {
            return new Employee
            {
                Id = r.GetString(0),
                Name = r.GetString(1),
                Position = Str(r, 2),
                Department = Str(r, 3),
                DailyRate = Convert.ToDecimal(r.GetDouble(4)),
                Birthday = r.IsDBNull(5) ? DateTime.Today : Database.FromDb(r.GetString(5)),
                DateHired = r.IsDBNull(6) ? DateTime.Today : Database.FromDb(r.GetString(6)),
                Username = Str(r, 7),
                PasswordHash = Str(r, 8),
                // Relative sa database, buong path sa app
                ResumePath = DocumentPaths.ToAbsolute(Str(r, 9)),
                PsaPath = DocumentPaths.ToAbsolute(Str(r, 10)),
                PhotoPath = DocumentPaths.ToAbsolute(Str(r, 11))
            };
        }

        private static void FillParameters(SqliteCommand cmd, Employee emp)
        {
            cmd.Parameters.AddWithValue("$id", emp.Id);
            cmd.Parameters.AddWithValue("$name", emp.Name);
            cmd.Parameters.AddWithValue("$pos", emp.Position);
            cmd.Parameters.AddWithValue("$dept", emp.Department);
            cmd.Parameters.AddWithValue("$rate", (double)emp.DailyRate);
            cmd.Parameters.AddWithValue("$birthday", Database.ToDbDate(emp.Birthday));
            cmd.Parameters.AddWithValue("$hired", Database.ToDbDate(emp.DateHired));
            cmd.Parameters.AddWithValue("$username", emp.Username);
            cmd.Parameters.AddWithValue("$hash", emp.PasswordHash);
            // Relative ang ise-save
            cmd.Parameters.AddWithValue("$resume", DocumentPaths.ToRelative(emp.ResumePath));
            cmd.Parameters.AddWithValue("$psa", DocumentPaths.ToRelative(emp.PsaPath));
            cmd.Parameters.AddWithValue("$photo", DocumentPaths.ToRelative(emp.PhotoPath));
            cmd.Parameters.AddWithValue("$now", Database.ToDb(DateTime.Now));
        }
    }
}