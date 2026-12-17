using payrollfinals.Models;

namespace payrollfinals.BusinessLogic
{
    public class PayrollCalculator
    {
        public PayrollResult Compute(Employee emp, PayrollInput input)
        {
            decimal daily = emp.DailyRate;
            decimal hourly = daily / PayrollSettings.HoursPerDay;

            // Siguraduhing tama ang mga numero
            decimal absences = Math.Min(
                Math.Max(input.Absences, 0m), (decimal)PayrollSettings.StandardWorkDays);
            decimal overtimeHours = Math.Max(input.OvertimeHours, 0m);

            // Basic pay para sa kumpletong buwan (22 araw)
            decimal basicPay = Math.Round(daily * PayrollSettings.StandardWorkDays, 2);

            // Bawas sa absence: daily rate x absences
            decimal absenceDeduction = Math.Round(daily * absences, 2);

            // Overtime: (daily rate / 8) x 1.25 x oras
            decimal overtimePay = Math.Round(
                hourly * PayrollSettings.OvertimeMultiplier * overtimeHours, 2);

            // Ang batayan ng mga kontribusyon ay ang basic pay na natanggap talaga
            decimal earnedBasic = basicPay - absenceDeduction;

            decimal sss = GovernmentDeductions.Sss(earnedBasic);
            decimal philHealth = GovernmentDeductions.PhilHealth(earnedBasic);
            decimal pagIbig = GovernmentDeductions.PagIbig(earnedBasic);

            // Ang buwis ay sa sahod na binawasan na ng mga kontribusyon
            decimal taxable = earnedBasic + overtimePay - sss - philHealth - pagIbig;
            decimal tax = GovernmentDeductions.WithholdingTax(taxable);

            return new PayrollResult
            {
                EmployeeId = emp.Id,
                EmployeeName = emp.Name,
                Position = emp.Position,
                DailyRate = daily,
                HourlyRate = Math.Round(hourly, 2),

                DaysWorked = input.DaysWorked,
                Absences = absences,
                OvertimeHours = overtimeHours,

                BasicPay = basicPay,
                OvertimePay = overtimePay,
                AbsenceDeduction = absenceDeduction,

                Sss = sss,
                PhilHealth = philHealth,
                PagIbig = pagIbig,
                Tax = tax
            };
        }
    }
}