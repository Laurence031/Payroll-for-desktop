using System;
using System.Collections.Generic;
using System.Text;

namespace payrollfinals.Models
{
    public class PayrollResult
    {
        public string EmployeeId { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string Position { get; set; } = "";
        public decimal DailyRate { get; set; }
        public decimal HourlyRate { get; set; }

        public decimal DaysWorked { get; set; }
        public decimal Absences { get; set; }
        public decimal OvertimeHours { get; set; }

        public decimal BasicPay { get; set; }         // daily rate x 22 araw
        public decimal OvertimePay { get; set; }      // hourly rate x 1.25 x oras
        public decimal AbsenceDeduction { get; set; } // daily rate x absences

        public decimal Sss { get; set; }
        public decimal PhilHealth { get; set; }
        public decimal PagIbig { get; set; }
        public decimal Tax { get; set; }

        // Kinukuwenta
        public decimal GrossPay => BasicPay + OvertimePay;
        public decimal EarnedBasicPay => BasicPay - AbsenceDeduction;   // batayan ng mga kontribusyon
        public decimal TaxablePay => EarnedBasicPay + OvertimePay - Sss - PhilHealth - PagIbig;
        public decimal TotalContributions => Sss + PhilHealth + PagIbig;
        public decimal TotalDeductions => AbsenceDeduction + TotalContributions + Tax;
        public decimal NetPay => GrossPay - TotalDeductions;
    }
}
