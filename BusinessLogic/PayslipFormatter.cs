using System.Text;
using payrollfinals.Models;

namespace payrollfinals.BusinessLogic
{
    public static class PayslipFormatter
    {
        public static string Format(PayrollResult r, string period = "")
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== PAYSLIP ==========");
            sb.AppendLine($"Pangalan    : {r.EmployeeName}");
            sb.AppendLine($"Posisyon    : {r.Position}");
            if (period != "")
                sb.AppendLine($"Buwan       : {period}");
            sb.AppendLine("-----------------------------");
            sb.AppendLine($"Daily rate  : PHP {r.DailyRate:N2}");
            sb.AppendLine($"Hourly rate : PHP {r.HourlyRate:N2}");
            sb.AppendLine($"Araw na pumasok : {r.DaysWorked:0.##}");
            sb.AppendLine($"Absences        : {r.Absences:0.##}");
            sb.AppendLine($"Overtime (oras) : {r.OvertimeHours:0.##}");
            sb.AppendLine("-----------------------------");
            sb.AppendLine($"Basic pay    : PHP {r.BasicPay:N2}");
            sb.AppendLine($"Overtime pay : PHP {r.OvertimePay:N2}");
            sb.AppendLine($"GROSS PAY    : PHP {r.GrossPay:N2}");
            sb.AppendLine("-----------------------------");
            sb.AppendLine("DEDUCTIONS");
            sb.AppendLine($"  Absence    : PHP {r.AbsenceDeduction:N2}");
            sb.AppendLine($"  SSS        : PHP {r.Sss:N2}");
            sb.AppendLine($"  PhilHealth : PHP {r.PhilHealth:N2}");
            sb.AppendLine($"  Pag-IBIG   : PHP {r.PagIbig:N2}");
            sb.AppendLine($"  Tax        : PHP {r.Tax:N2}");
            sb.AppendLine($"TOTAL DEDUCTIONS: PHP {r.TotalDeductions:N2}");
            sb.AppendLine("=============================");
            sb.AppendLine($"NET PAY      : PHP {r.NetPay:N2}");
            return sb.ToString();
        }
    }
}