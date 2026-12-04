using System;
using System.Collections.Generic;
using System.Text;

namespace payrollfinals.Models
{
    // Buod ng attendance ng isang empleyado sa isang buwan
    public class AttendanceSummary
    {
        public string EmployeeId { get; set; } = "";
        public int Year { get; set; }
        public int Month { get; set; }

        public int DaysWorked { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal OvertimeHours { get; set; }

        public int ExpectedDays { get; set; } = PayrollSettings.StandardWorkDays;

        // Absences = inaasahang araw - araw na pumasok
        public int Absences => Math.Max(0, ExpectedDays - DaysWorked);
    }
}