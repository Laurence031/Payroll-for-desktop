using System.ComponentModel;

namespace payrollfinals.Models
{
    public class Employee
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public string Position { get; set; } = "";
        public string Department { get; set; } = "";
        public decimal DailyRate { get; set; }
        public DateTime Birthday { get; set; } = DateTime.Today;
        public DateTime DateHired { get; set; } = DateTime.Today;

        // Account ng empleyado (gagamitin sa Time in at Time out)
        public string Username { get; set; } = "";

        // Hindi lalabas sa mga listahan
        [Browsable(false)]
        public string PasswordHash { get; set; } = "";
        [Browsable(false)]
        public string ResumePath { get; set; } = "";
        [Browsable(false)]
        public string PsaPath { get; set; } = "";

        [Browsable(false)]
        public string PhotoPath { get; set; } = "";

        // Kinukuwenta, hindi sine-save
        public decimal HourlyRate => Math.Round(DailyRate / PayrollSettings.HoursPerDay, 2);

        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}