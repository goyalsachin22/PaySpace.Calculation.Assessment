using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Strategies
{
    public class PercentageTaxStrategy : ITaxCalculationStrategy
    {
        public TaxRegime Name => TaxRegime.PERC;

        public decimal CalculateTax(decimal income, int countryId, TaxDataCache cache)
        {
            var rate = cache.TaxRates[countryId]
                .First(r => r.RateCode == "TAXPERC").Rate;

            return income * (rate / 100);
        }
    }
}
