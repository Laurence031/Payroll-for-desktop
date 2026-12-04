using payrollfinals.Models;

namespace payrollfinals.Data
{
    // Mga paraan ng pagbasa ng time in at time out
    public interface IAttendanceReader
    {
        // Lahat ng attendance ng isang empleyado sa isang buwan
        List<AttendanceRecord> GetByMonth(string employeeId, int year, int month);

        // Attendance ng lahat ng empleyado sa isang buwan
        List<AttendanceRecord> GetAllByMonth(int year, int month);
    }
}