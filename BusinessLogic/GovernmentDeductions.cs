using System;
using System.Collections.Generic;
using System.Text;

namespace payrollfinals.BusinessLogic
{
    public class GovernmentDeductions
    {
        // ---------- SSS (bahagi ng empleyado: 5% ng MSC) ----------
        public static decimal Sss(decimal monthlyPay)
        {
            if (monthlyPay <= 0) return 0m;

            decimal msc = Math.Round(monthlyPay / 500m, MidpointRounding.AwayFromZero) * 500m;
            if (msc < 5000m) msc = 5000m;
            if (msc > 35000m) msc = 35000m;

            return Math.Round(msc * 0.05m, 2);
        }

        // ---------- PhilHealth (bahagi ng empleyado: 2.5%) ----------
        public static decimal PhilHealth(decimal monthlyPay)
        {
            if (monthlyPay <= 0) return 0m;

            decimal baseSalary = Math.Min(Math.Max(monthlyPay, 10000m), 100000m);
            return Math.Round(baseSalary * 0.05m / 2m, 2);
        }

        // ---------- Pag-IBIG (bahagi ng empleyado) ----------
        public static decimal PagIbig(decimal monthlyPay)
        {
            if (monthlyPay <= 0) return 0m;

            decimal rate = monthlyPay <= 1500m ? 0.01m : 0.02m;
            decimal fundSalary = Math.Min(monthlyPay, 10000m);
            return Math.Round(fundSalary * rate, 2);
        }

        // ---------- Withholding tax (buwanang table, TRAIN Law) ----------
        public static decimal WithholdingTax(decimal monthlyTaxable)
        {
            if (monthlyTaxable <= 20833m) return 0m;

            decimal tax;
            if (monthlyTaxable < 33333m)
                tax = (monthlyTaxable - 20833m) * 0.15m;
            else if (monthlyTaxable < 66667m)
                tax = 1875m + (monthlyTaxable - 33333m) * 0.20m;
            else if (monthlyTaxable < 166667m)
                tax = 8541.80m + (monthlyTaxable - 66667m) * 0.25m;
            else if (monthlyTaxable < 666667m)
                tax = 33541.80m + (monthlyTaxable - 166667m) * 0.30m;
            else
                tax = 183541.80m + (monthlyTaxable - 666667m) * 0.35m;

            return Math.Round(tax, 2);
        }
    }
}
    
