using payrollfinals.Models;

namespace payrollfinals.Data
{
    // Pagbasa (galing sa IAttendanceReader) at pag-save ng attendance
    public interface IAttendanceRepository : IAttendanceReader
    {
        void Save(AttendanceRecord rec);
    }
}