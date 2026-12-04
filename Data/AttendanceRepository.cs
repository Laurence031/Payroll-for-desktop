using Microsoft.Data.Sqlite;
using payrollfinals.Models;

namespace payrollfinals.Data
{
    public class AttendanceRepository : IAttendanceRepository
    {
        public List<AttendanceRecord> GetByMonth(string employeeId, int year, int month)
            => Query(year, month, employeeId);

        public List<AttendanceRecord> GetAllByMonth(int year, int month)
            => Query(year, month, null);

        // Nagse-save ng isang araw. Kapag may record na sa araw na iyon, ina-update ito.
        // (Gagamitin sa pagsubok at sa pagtatama ng admin.)
        public void Save(AttendanceRecord rec)
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Attendance (Id, EmployeeId, WorkDate, TimeIn, TimeOut)
                VALUES ($id, $emp, $date, $in, $out)
                ON CONFLICT(EmployeeId, WorkDate)
                DO UPDATE SET TimeIn = $in, TimeOut = $out;";

            cmd.Parameters.AddWithValue("$id", rec.Id);
            cmd.Parameters.AddWithValue("$emp", rec.EmployeeId);
            cmd.Parameters.AddWithValue("$date", Database.ToDbDate(rec.WorkDate.Date));
            cmd.Parameters.AddWithValue("$in",
                rec.TimeIn.HasValue ? Database.ToDb(rec.TimeIn.Value) : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("$out",
                rec.TimeOut.HasValue ? Database.ToDb(rec.TimeOut.Value) : (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // ---------- Mga katulong ----------
        private static List<AttendanceRecord> Query(int year, int month, string? employeeId)
        {
            var list = new List<AttendanceRecord>();

            DateTime start = new DateTime(year, month, 1);
            DateTime end = start.AddMonths(1);

            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT Id, EmployeeId, WorkDate, TimeIn, TimeOut FROM Attendance " +
                "WHERE WorkDate >= $start AND WorkDate < $end" +
                (employeeId != null ? " AND EmployeeId = $emp" : "") +
                " ORDER BY WorkDate";

            cmd.Parameters.AddWithValue("$start", Database.ToDbDate(start));
            cmd.Parameters.AddWithValue("$end", Database.ToDbDate(end));
            if (employeeId != null)
                cmd.Parameters.AddWithValue("$emp", employeeId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AttendanceRecord
                {
                    Id = reader.GetString(0),
                    EmployeeId = reader.GetString(1),
                    WorkDate = Database.FromDb(reader.GetString(2)),
                    TimeIn = reader.IsDBNull(3) ? null : Database.FromDb(reader.GetString(3)),
                    TimeOut = reader.IsDBNull(4) ? null : Database.FromDb(reader.GetString(4))
                });
            }
            return list;
        }
    }
}