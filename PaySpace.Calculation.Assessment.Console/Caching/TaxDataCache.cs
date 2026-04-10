using PaySpace.Calculation.Assessment.Console.Enum;
using PaySpace.Calculation.Assessment.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Caching
{
    public class TaxDataCache
    {
        public Dictionary<int, TaxRegime> CountryTaxRegimes { get; set; } = new();
        public Dictionary<int, List<TaxBracket>> ProgressiveBrackets { get; set; } = new();
        public Dictionary<int, List<TaxRate>> TaxRates { get; set; } = new();
    }
}
