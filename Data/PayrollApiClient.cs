using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Data
{
    public sealed class PayrollApiException : Exception
    {
        public PayrollApiException(string message) : base(message) { }
    }

    public sealed class PayrollApiClient
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private static readonly Lazy<PayrollApiClient> Instance = new(() => new PayrollApiClient());

        private readonly Uri _baseAddress;
        private readonly string _adminUsername;
        private readonly string _adminPassword;
        private readonly object _tokenLock = new();
        private string? _adminToken;
        private DateTimeOffset _adminTokenExpiresAt;

        public static PayrollApiClient Shared => Instance.Value;

        private PayrollApiClient()
        {
            string baseUrl = Environment.GetEnvironmentVariable("PAYROLL_API_BASE_URL")?.Trim()
                ?? "http://127.0.0.1:8080/";
            if (!baseUrl.EndsWith("/", StringComparison.Ordinal))
                baseUrl += "/";

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? address)
                || (address.Scheme != Uri.UriSchemeHttps && !address.IsLoopback))
            {
                throw new InvalidOperationException(
                    "PAYROLL_API_BASE_URL must be an HTTPS URL, except for localhost testing.");
            }

            _adminUsername = Environment.GetEnvironmentVariable("PAYROLL_API_USERNAME")?.Trim() ?? "";
            _adminPassword = Environment.GetEnvironmentVariable("PAYROLL_API_PASSWORD") ?? "";
            if (_adminUsername.Length == 0 || _adminPassword.Length == 0)
            {
                throw new InvalidOperationException(
                    "Set PAYROLL_API_USERNAME and PAYROLL_API_PASSWORD to the Firestore API administrator account.");
            }

            _baseAddress = address;
        }

        public static void EnsureConfigured() => _ = Shared;

        public void VerifyAdminAccess() => Get<EmployeesResponse>("api/employees");

        public List<Employee> GetEmployees()
        {
            EmployeesResponse response = Get<EmployeesResponse>("api/employees");
            return (response.Employees ?? []).Select(MapEmployee).ToList();
        }

        public Employee? GetEmployee(string id)
        {
            EmployeeResponse response = Get<EmployeeResponse>($"api/employees/{Uri.EscapeDataString(id)}");
            return response.Employee is null ? null : MapEmployee(response.Employee);
        }

        public void AddEmployee(Employee employee, string password)
        {
            _ = Send<EmployeeResponse>(HttpMethod.Post, "api/employees", new
            {
                id = employee.Id,
                name = employee.Name,
                position = employee.Position,
                department = employee.Department,
                dailyRate = employee.DailyRate,
                birthday = employee.Birthday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                dateHired = employee.DateHired.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                username = employee.Username,
                password
            });
        }

        public void UpdateEmployee(Employee employee, string? password)
        {
            var body = new Dictionary<string, object?>
            {
                ["name"] = employee.Name,
                ["position"] = employee.Position,
                ["department"] = employee.Department,
                ["dailyRate"] = employee.DailyRate,
                ["birthday"] = employee.Birthday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["dateHired"] = employee.DateHired.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["username"] = employee.Username
            };
            if (!string.IsNullOrEmpty(password))
                body["password"] = password;

            _ = Send<EmployeeResponse>(HttpMethod.Patch,
                $"api/employees/{Uri.EscapeDataString(employee.Id)}", body);
        }

        public void DeleteEmployee(string id) =>
            _ = Send<OkResponse>(HttpMethod.Delete, $"api/employees/{Uri.EscapeDataString(id)}");

        public List<AttendanceRecord> GetAttendance(int year, int month)
        {
            AttendanceResponse response = Get<AttendanceResponse>($"api/attendance?year={year}&month={month}");
            return (response.Attendance ?? []).Select(MapAttendance).ToList();
        }

        public void SaveAttendance(AttendanceRecord record)
        {
            _ = Send<AttendanceRecordResponse>(HttpMethod.Post, "api/attendance", new
            {
                employeeId = record.EmployeeId,
                workDate = record.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                timeIn = record.TimeIn?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
                timeOut = record.TimeOut?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)
            });
        }

        public TimeClockResult Punch(string username, string password, bool isTimeIn)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return new TimeClockResult
                {
                    Status = TimeClockStatus.InvalidLogin,
                    Message = "Enter your username and password."
                };
            }

            LoginResponse login = Login(username.Trim(), password);
            string endpoint = isTimeIn ? "api/time-in" : "api/time-out";
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(_baseAddress, endpoint))
            {
                Content = JsonContent.Create(new { }, options: JsonOptions)
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
            using HttpResponseMessage response = Http.Send(request);
            string content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                string message = ReadError(content, "The payroll API returned an error.");
                TimeClockStatus status = response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => TimeClockStatus.InvalidLogin,
                    HttpStatusCode.Conflict when message.Contains("Already timed in", StringComparison.OrdinalIgnoreCase)
                        => TimeClockStatus.AlreadyTimedIn,
                    HttpStatusCode.Conflict when message.Contains("Already timed out", StringComparison.OrdinalIgnoreCase)
                        => TimeClockStatus.AlreadyTimedOut,
                    HttpStatusCode.Conflict when message.Contains("Time in is required", StringComparison.OrdinalIgnoreCase)
                        => TimeClockStatus.NoTimeIn,
                    _ => TimeClockStatus.ApiError
                };
                return new TimeClockResult { Status = status, Message = message };
            }

            TimeClockResponse result = Deserialize<TimeClockResponse>(content);
            if (result.Attendance is null)
                throw new JsonException("The payroll API response did not contain an attendance record.");

            AttendanceRecord record = MapAttendance(result.Attendance);
            return new TimeClockResult
            {
                Status = TimeClockStatus.Success,
                Message = isTimeIn ? "Time in recorded." : "Time out recorded.",
                Employee = new Employee
                {
                    Id = result.Employee?.Id ?? record.EmployeeId,
                    Name = result.Employee?.Name ?? username.Trim()
                },
                Record = record
            };
        }

        private LoginResponse Login(string username, string password)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(_baseAddress, "api/login"))
            {
                Content = JsonContent.Create(new { username, password }, options: JsonOptions)
            };
            using HttpResponseMessage response = Http.Send(request);
            string content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new PayrollApiException(
                        "Hindi tinanggap ng payroll API ang administrator account. I-check ang " +
                        "PAYROLL_API_USERNAME at PAYROLL_API_PASSWORD; dapat tumugma ang mga ito sa " +
                        "Firestore /admin_accounts/admin. Iba ito sa hardcoded desktop login. " +
                        "Nasa README.md ang setup instructions.");
                }

                throw new PayrollApiException(ReadError(content, "Hindi makapag-login sa payroll API."));
            }
            return Deserialize<LoginResponse>(content);
        }

        private T Get<T>(string path) => Send<T>(HttpMethod.Get, path);

        private T Send<T>(HttpMethod method, string path, object? body = null)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                using var request = new HttpRequestMessage(method, new Uri(_baseAddress, path));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GetAdminToken());
                if (body is not null)
                    request.Content = JsonContent.Create(body, options: JsonOptions);

                using HttpResponseMessage response = Http.Send(request);
                string content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (response.StatusCode == HttpStatusCode.Unauthorized && attempt == 0)
                {
                    lock (_tokenLock)
                    {
                        _adminToken = null;
                        _adminTokenExpiresAt = default;
                    }
                    continue;
                }
                if (!response.IsSuccessStatusCode)
                    throw new PayrollApiException(ReadError(content,
                        $"Payroll API request failed with HTTP {(int)response.StatusCode}."));
                return Deserialize<T>(content);
            }

            throw new PayrollApiException("The payroll API rejected the administrator session.");
        }

        private string GetAdminToken()
        {
            lock (_tokenLock)
            {
                if (!string.IsNullOrEmpty(_adminToken)
                    && _adminTokenExpiresAt > DateTimeOffset.UtcNow.AddSeconds(30))
                    return _adminToken;

                LoginResponse login = Login(_adminUsername, _adminPassword);
                if (string.IsNullOrWhiteSpace(login.Token))
                    throw new JsonException("The payroll API login response did not contain a token.");

                _adminToken = login.Token;
                _adminTokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(login.ExpiresIn, 60));
                return _adminToken;
            }
        }

        private static Employee MapEmployee(EmployeeDto employee)
        {
            return new Employee
            {
                Id = employee.Id,
                Name = employee.Name,
                Position = employee.Position,
                Department = employee.Department,
                DailyRate = employee.DailyRate,
                Birthday = ParseDate(employee.Birthday),
                DateHired = ParseDate(employee.DateHired),
                Username = employee.Username,
                PasswordHash = "",
                ResumePath = FindLocalDocument(employee.Id, "resume"),
                PsaPath = FindLocalDocument(employee.Id, "psa"),
                PhotoPath = FindLocalDocument(employee.Id, "photo")
            };
        }

        private static AttendanceRecord MapAttendance(AttendanceDto record)
        {
            if (!DateTime.TryParseExact(record.WorkDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime workDate))
                throw new JsonException("The payroll API returned an invalid attendance work date.");

            return new AttendanceRecord
            {
                Id = record.Id,
                EmployeeId = record.EmployeeId,
                WorkDate = workDate,
                TimeIn = record.TimeIn?.LocalDateTime,
                TimeOut = record.TimeOut?.LocalDateTime
            };
        }

        private static DateTime ParseDate(string? value) =>
            DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime parsed) ? parsed : DateTime.Today;

        private static string FindLocalDocument(string employeeId, string name)
        {
            string folder = Path.Combine(DocumentPaths.Root, "Documents", employeeId);
            return Directory.Exists(folder)
                ? Directory.GetFiles(folder, name + ".*", SearchOption.TopDirectoryOnly).FirstOrDefault() ?? ""
                : "";
        }

        private static T Deserialize<T>(string json) =>
            JsonSerializer.Deserialize<T>(json, JsonOptions)
            ?? throw new JsonException("The payroll API returned an empty or invalid response.");

        private static string ReadError(string json, string fallback)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(json);
                if (document.RootElement.TryGetProperty("error", out JsonElement error)
                    && error.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(error.GetString()))
                    return error.GetString()!;
            }
            catch (JsonException)
            {
            }
            return fallback;
        }

        private sealed class LoginResponse
        {
            public string Token { get; set; } = "";
            public int ExpiresIn { get; set; } = 7200;
        }

        private sealed class EmployeesResponse { public List<EmployeeDto>? Employees { get; set; } }
        private sealed class EmployeeResponse { public EmployeeDto? Employee { get; set; } }
        private sealed class AttendanceResponse { public List<AttendanceDto>? Attendance { get; set; } }
        private sealed class AttendanceRecordResponse { public AttendanceDto? Attendance { get; set; } }
        private sealed class OkResponse { public bool Ok { get; set; } }
        private sealed class TimeClockResponse
        {
            public AttendanceDto? Attendance { get; set; }
            public TimeClockEmployeeDto? Employee { get; set; }
        }
        private sealed class TimeClockEmployeeDto
        {
            public string? Id { get; set; }
            public string? Name { get; set; }
        }
        private sealed class EmployeeDto
        {
            public string Id { get; set; } = "";
            public string Name { get; set; } = "";
            public string Position { get; set; } = "";
            public string Department { get; set; } = "";
            public decimal DailyRate { get; set; }
            public string? Birthday { get; set; }
            public string? DateHired { get; set; }
            public string Username { get; set; } = "";
        }
        private sealed class AttendanceDto
        {
            public string Id { get; set; } = "";
            public string EmployeeId { get; set; } = "";
            public string WorkDate { get; set; } = "";
            public DateTimeOffset? TimeIn { get; set; }
            public DateTimeOffset? TimeOut { get; set; }
        }
    }

    public sealed class ApiEmployeeRepository : IEmployeeRepository
    {
        private readonly PayrollApiClient _api = PayrollApiClient.Shared;

        public List<Employee> GetAll() => _api.GetEmployees();
        public Employee? GetById(string id) => _api.GetEmployee(id);
        public void Add(Employee employee, string password) => _api.AddEmployee(employee, password);
        public void Update(Employee employee, string? password = null) => _api.UpdateEmployee(employee, password);
        public void Delete(string id) => _api.DeleteEmployee(id);
        public bool UsernameExists(string username, string? exceptEmployeeId = null) =>
            !string.IsNullOrWhiteSpace(username) && _api.GetEmployees().Any(employee =>
                employee.Id != exceptEmployeeId
                && string.Equals(employee.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public sealed class ApiAttendanceRepository : IAttendanceRepository
    {
        private readonly PayrollApiClient _api = PayrollApiClient.Shared;

        public List<AttendanceRecord> GetByMonth(string employeeId, int year, int month) =>
            _api.GetAttendance(year, month).Where(record => record.EmployeeId == employeeId).ToList();

        public List<AttendanceRecord> GetAllByMonth(int year, int month) => _api.GetAttendance(year, month);

        public void Save(AttendanceRecord record) => _api.SaveAttendance(record);
    }
}
