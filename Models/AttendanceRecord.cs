namespace payrollfinals.Models
{
    // Isang araw ng pasok ng isang empleyado
    public class AttendanceRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string EmployeeId { get; set; } = "";
        public DateTime WorkDate { get; set; } = DateTime.Today;
        public DateTime? TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }

        // Kumpleto lang kung may Time in at Time out
        public bool IsComplete =>
            TimeIn.HasValue && TimeOut.HasValue && TimeOut.Value > TimeIn.Value;

        // Oras ng trabaho, bawas ang lunch break. 0 kung kulang ang Time in o Time out
        public decimal HoursWorked
        {
            get
            {
                if (!IsComplete) return 0m;

                decimal hours = (decimal)(TimeOut!.Value - TimeIn!.Value).TotalHours;
                if (hours > PayrollSettings.LunchThresholdHours)
                    hours -= PayrollSettings.LunchBreakHours;

                return Math.Round(hours, 2);
            }
        }

        // Oras na lampas sa 8
        public decimal OvertimeHours =>
            Math.Max(0m, HoursWorked - PayrollSettings.HoursPerDay);
    }
}