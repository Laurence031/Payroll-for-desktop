using payrollfinals.Data;
using payrollfinals.Models;

namespace payrollfinals.BusinessLogic
{
    public enum TimeClockStatus
    {
        Success,
        InvalidLogin,
        AlreadyTimedIn,
        NoTimeIn,
        AlreadyTimedOut,
        ApiError
    }

    public class TimeClockResult
    {
        public TimeClockStatus Status { get; set; }
        public string Message { get; set; } = "";
        public Employee? Employee { get; set; }
        public AttendanceRecord? Record { get; set; }

        public bool Ok => Status == TimeClockStatus.Success;
    }

    // Default constructor uses server timestamps through the API. Repository injection
    // keeps the local implementation available for deterministic tests.
    public class TimeClockService
    {
        private readonly IEmployeeRepository? _employees;
        private readonly IAttendanceRepository? _attendance;
        private readonly PayrollApiClient? _api;

        public TimeClockService()
        {
            _api = PayrollApiClient.Shared;
        }

        public TimeClockService(IEmployeeRepository employees, IAttendanceRepository attendance)
        {
            _employees = employees;
            _attendance = attendance;
        }

        public TimeClockResult TimeIn(string username, string password)
        {
            if (_api is not null) return _api.Punch(username, password, isTimeIn: true);

            Employee? emp = Authenticate(username, password);
            if (emp == null) return InvalidLogin();

            DateTime now = DateTime.Now;
            AttendanceRecord? today = GetToday(emp.Id, now);

            if (today?.TimeIn != null)
                return Fail(TimeClockStatus.AlreadyTimedIn, "You already timed in today.", emp, today);

            var rec = today ?? new AttendanceRecord
            {
                Id = $"{emp.Id}_{now:yyyyMMdd}",
                EmployeeId = emp.Id,
                WorkDate = now.Date
            };
            rec.TimeIn = now;

            _attendance!.Save(rec);
            return Success("Time in recorded.", emp, rec);
        }

        public TimeClockResult TimeOut(string username, string password)
        {
            if (_api is not null) return _api.Punch(username, password, isTimeIn: false);

            Employee? emp = Authenticate(username, password);
            if (emp == null) return InvalidLogin();

            DateTime now = DateTime.Now;
            AttendanceRecord? today = GetToday(emp.Id, now);

            if (today?.TimeIn == null)
                return Fail(TimeClockStatus.NoTimeIn, "You have not timed in today.", emp, today);

            if (today.TimeOut != null)
                return Fail(TimeClockStatus.AlreadyTimedOut, "You already timed out today.", emp, today);

            today.TimeOut = now;

            _attendance!.Save(today);
            return Success("Time out recorded.", emp, today);
        }

        // ---------- Mga katulong ----------
        private Employee? Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            Employee? emp = _employees!.GetAll().FirstOrDefault(e =>
                string.Equals(e.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)
                && e.PasswordHash != "");

            if (emp == null) return null;

            try
            {
                return PasswordHasher.Verify(password, emp.PasswordHash) ? emp : null;
            }
            catch
            {
                return null;   // sira ang hash, ituring na maling login
            }
        }

        private AttendanceRecord? GetToday(string employeeId, DateTime now) =>
            _attendance!.GetByMonth(employeeId, now.Year, now.Month)
                       .FirstOrDefault(r => r.WorkDate.Date == now.Date);

        // Iisang mensahe lang, hindi sinasabi kung username o password ang mali
        private static TimeClockResult InvalidLogin() => new TimeClockResult
        {
            Status = TimeClockStatus.InvalidLogin,
            Message = "Invalid username or password."
        };

        private static TimeClockResult Fail(
            TimeClockStatus status, string message, Employee emp, AttendanceRecord? rec) =>
            new TimeClockResult { Status = status, Message = message, Employee = emp, Record = rec };

        private static TimeClockResult Success(string message, Employee emp, AttendanceRecord rec) =>
            new TimeClockResult
            {
                Status = TimeClockStatus.Success,
                Message = message,
                Employee = emp,
                Record = rec
            };
    }
}