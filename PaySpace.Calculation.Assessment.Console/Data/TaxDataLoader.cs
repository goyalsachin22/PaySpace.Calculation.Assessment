using PaySpace.Calculation.Assessment.Console.Enum;
using PaySpace.Calculation.Assessment.Console.Models;
using System.Data.SqlClient;

namespace PaySpace.Calculation.Assessment.Console.Caching
{
    public static class TaxDataLoader
    {
        public static TaxDataCache Load(string connectionString)
        {
            var cache = new TaxDataCache();

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using (var cmd = new SqlCommand(
                "SELECT PkCountryId, TaxRegime FROM Country", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var countryId = reader.GetInt32(0);
                    var regimeCode = reader.GetString(1).Trim();

                    if (!System.Enum.TryParse<TaxRegime>(regimeCode, true, out var regime))
                    {
                        throw new InvalidOperationException(
                            $"Invalid TaxRegime '{regimeCode}' found in Country table.");
                    }

                    cache.CountryTaxRegimes.Add(countryId, regime);
                }
            }

            using (var cmd = new SqlCommand(@"
            SELECT b.FkCountryId, l.OrderNumber, 
                   l.LowerLimit, l.UpperLimit, l.Rate
            FROM TaxBracketLine l
            INNER JOIN TaxBracket b 
                ON l.FkTaxBracketId = b.PkTaxBracketId
            ORDER BY b.FkCountryId, l.OrderNumber", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var bracket = new TaxBracket
                    {
                        CountryId = reader.GetInt32(0),
                        OrderNumber = reader.GetInt32(1),
                        LowerLimit = reader.GetDecimal(2),
                        UpperLimit = reader.GetDecimal(3),
                        Rate = reader.GetDecimal(4)
                    };

                    if (!cache.ProgressiveBrackets.ContainsKey(bracket.CountryId))
                        cache.ProgressiveBrackets[bracket.CountryId] = new List<TaxBracket>();

                    cache.ProgressiveBrackets[bracket.CountryId].Add(bracket);
                }
            }

            using (var cmd = new SqlCommand(
                "SELECT FkCountryId, RateCode, Rate FROM TaxRate", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var rate = new TaxRate
                    {
                        CountryId = reader.GetInt32(0),
                        RateCode = reader.GetString(1),
                        Rate = reader.GetDecimal(2)
                    };

                    if (!cache.TaxRates.ContainsKey(rate.CountryId))
                        cache.TaxRates[rate.CountryId] = new List<TaxRate>();

                    cache.TaxRates[rate.CountryId].Add(rate);
                }
            }

            return cache;
        }
    }
}
