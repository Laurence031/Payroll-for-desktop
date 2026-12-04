using System;
using System.Collections.Generic;
using System.Text;

namespace payrollfinals.Models
{
    public class PayrollInput
    {
        public decimal DaysWorked { get; set; }
        public decimal Absences { get; set; }
        public decimal OvertimeHours { get; set; }
    }
}
