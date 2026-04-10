using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services
{
    public class TaxCalculationService
    {
        private readonly TaxDataCache _cache;
        private readonly TaxStrategyFactory _factory;

        public TaxCalculationService(
        TaxDataCache cache,
        TaxStrategyFactory factory)
        {
            _cache = cache;
            _factory = factory;
        }

        public (decimal Tax, decimal NetPay) Calculate(decimal income, int countryId)
        {
            if (!_cache.CountryTaxRegimes.TryGetValue(countryId, out var regime))
                throw new KeyNotFoundException(
                    $"Tax regime not found for country ID {countryId}");

            var strategy = _factory.GetStrategy(regime);
            var tax = strategy.CalculateTax(income, countryId, _cache);

            return (tax, income - tax);
        }
    }
}
