using Cdb.Domain;

namespace Cdb.Application
{
    public static class CdbCalculator
    {
        private static readonly decimal MonthlyRate = CdbConstants.CdiMonthly * CdbConstants.Tb;
        private static readonly decimal Factor = 1 + MonthlyRate;

        public static decimal GetMonthlyRate() => MonthlyRate;

        public static decimal GetFactor() => Factor;

        public static decimal GetTaxRate(int months)
        {
            if (months <= 6) return 0.225m;
            if (months <= 12) return 0.20m;
            if (months <= 24) return 0.175m;
            return 0.15m;
        }

        public static (decimal gross, decimal net, decimal taxRate) Calculate(decimal initialValue, int months)
        {
            decimal gross = initialValue;
            for (int i = 0; i < months; i++)
                gross = gross * Factor;

            decimal profit = gross - initialValue;
            decimal taxRate = GetTaxRate(months);
            decimal tax = profit <= 0 ? 0 : profit * taxRate;
            decimal net = gross - tax;

            decimal grossRounded = Math.Round(gross, 2, MidpointRounding.AwayFromZero);
            decimal netRounded = Math.Round(net, 2, MidpointRounding.AwayFromZero);

            return (grossRounded, netRounded, taxRate);
        }
    }
}
