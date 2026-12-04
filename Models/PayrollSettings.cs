using System;
using System.Collections.Generic;
using System.Text;

namespace payrollfinals.Models
{
    // Ang mga patakaran ng payroll, nasa iisang lugar lang
    public static class PayrollSettings
    {
        public const decimal HoursPerDay = 8m;          // 8 oras kada araw
        public const int StandardWorkDays = 22;         // 22 araw kada buwan = kumpletong attendance
        public const decimal OvertimeMultiplier = 1.25m; // hourly rate x 1.25

        // Lunch break: ibabawas sa oras kung mahaba ang pasok
        public const decimal LunchBreakHours = 1m;
        public const decimal LunchThresholdHours = 5m;
    }
}
