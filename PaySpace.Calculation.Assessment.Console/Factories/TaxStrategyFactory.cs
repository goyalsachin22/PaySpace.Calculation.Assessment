using PaySpace.Calculation.Assessment.Console.Enum;
using PaySpace.Calculation.Assessment.Console.Strategies;

namespace PaySpace.Calculation.Assessment.Console.Factories
{
    public class TaxStrategyFactory
    {
        private readonly Dictionary<TaxRegime, ITaxCalculationStrategy> _strategies;

        public TaxStrategyFactory(IEnumerable<ITaxCalculationStrategy> strategies)
        {
            // Automatically maps all registered strategies, Helps us scale easily by just adding new strategy implementations without modifying the factory
            _strategies = strategies.ToDictionary(s => s.Name, s => s);
        }

        public ITaxCalculationStrategy GetStrategy(TaxRegime regime)
        {
            if (_strategies.TryGetValue(regime, out var strategy))
                return strategy;

            throw new ArgumentException($"Invalid tax regime: {regime}");
        }
    }
}
