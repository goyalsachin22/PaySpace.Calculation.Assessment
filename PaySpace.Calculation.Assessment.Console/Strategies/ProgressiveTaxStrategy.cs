using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Enum;

namespace PaySpace.Calculation.Assessment.Console.Strategies
{
    public class ProgressiveTaxStrategy : ITaxCalculationStrategy
    {
        public TaxRegime Name => TaxRegime.PROG;

        public decimal CalculateTax(decimal income, int countryId, TaxDataCache cache)
        {
            if (!cache.ProgressiveBrackets.TryGetValue(countryId, out var brackets))
                throw new InvalidOperationException($"No tax brackets found for country {countryId}");

            decimal tax = 0m;

            foreach (var bracket in brackets.OrderBy(b => b.OrderNumber))
            {
                if (income > bracket.LowerLimit)
                {
                    decimal taxableAmount =
                        Math.Min(income, bracket.UpperLimit) - bracket.LowerLimit;

                    if (taxableAmount > 0)
                        tax += taxableAmount * (bracket.Rate / 100);
                }

                if (income <= bracket.UpperLimit)
                    break;
            }

            return tax;
        }
    }
}
