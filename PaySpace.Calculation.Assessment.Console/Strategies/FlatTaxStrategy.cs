using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Strategies
{
    public class FlatTaxStrategy : ITaxCalculationStrategy
    {
        public TaxRegime Name => TaxRegime.FLAT;

        public decimal CalculateTax(decimal income, int countryId, TaxDataCache cache)
        {
            var rates = cache.TaxRates[countryId];

            var flatRate = rates.First(r => r.RateCode == "FLATRATE").Rate;
            var threshold = rates.First(r => r.RateCode == "THRES").Rate;

            return income > threshold ? flatRate : 0m;
        }
    }
}
