using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace valuta
{
    public class Converter
    {
        private const double HufToEurRate = 0.0026;
        private const double HufToUsdRate = 0.0028;
        private const double EurToHufRate = 385;
        private const double UsdToHufRate = 365;

        public double HufToEur(double huf)
        {
            return huf * HufToEurRate;
        }

        public double HufToUsd(double huf)
        {
            return huf * HufToUsdRate;
        }

        public double EurToHuf(double eur)
        {
            return eur * EurToHufRate;
        }

        public double UsdToHuf(double usd)
        {
            return usd * UsdToHufRate;
        }
    }
}
