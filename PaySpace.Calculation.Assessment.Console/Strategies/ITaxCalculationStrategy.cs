using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Strategies
{
    public interface ITaxCalculationStrategy
    {
        TaxRegime Name { get; }
        decimal CalculateTax(decimal income, int countryId, TaxDataCache cache);
    }
}
