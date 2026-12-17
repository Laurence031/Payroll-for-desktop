using payrollfinals.Models;

namespace payrollfinals.BusinessLogic
{
    // Ginagawang buod ang mga time in at time out
    public static class AttendanceCalculator
    {
        // Buod ng isang empleyado sa isang buwan
        public static AttendanceSummary Summarize(
            string employeeId, int year, int month, IEnumerable<AttendanceRecord> records)
        {
            // Ang kumpletong araw lang (may Time in at Time out) ang binibilang
            List<AttendanceRecord> complete = records
                .Where(r => r.EmployeeId == employeeId
                         && r.WorkDate.Year == year
                         && r.WorkDate.Month == month
                         && r.IsComplete)
                .ToList();

            return new AttendanceSummary
            {
                EmployeeId = employeeId,
                Year = year,
                Month = month,
                DaysWorked = complete.Select(r => r.WorkDate.Date).Distinct().Count(),
                HoursWorked = complete.Sum(r => r.HoursWorked),
                OvertimeHours = complete.Sum(r => r.OvertimeHours)
            };
        }

        // Buod ng lahat ng empleyado (kasama ang walang record: absent sila buong buwan)
        public static Dictionary<string, AttendanceSummary> SummarizeAll(
            IEnumerable<Employee> employees, int year, int month,
            IEnumerable<AttendanceRecord> records)
        {
            List<AttendanceRecord> list = records.ToList();
            var result = new Dictionary<string, AttendanceSummary>();

            foreach (Employee emp in employees)
                result[emp.Id] = Summarize(emp.Id, year, month, list);

            return result;
        }

        // Ginagawang input ng payroll ang buod
        public static PayrollInput ToPayrollInput(AttendanceSummary s)
        {
            return new PayrollInput
            {
                DaysWorked = s.DaysWorked,
                Absences = s.Absences,
                OvertimeHours = s.OvertimeHours
            };
        }
    }
}