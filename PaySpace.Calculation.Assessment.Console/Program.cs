using Microsoft.Extensions.DependencyInjection;
using PaySpace.Calculation.Assessment.Console.Caching;
using PaySpace.Calculation.Assessment.Console.Factories;
using PaySpace.Calculation.Assessment.Console.Models;
using PaySpace.Calculation.Assessment.Console.Services;
using PaySpace.Calculation.Assessment.Console.Strategies;
using System.Data.SqlClient;
using System.Diagnostics;


var services = new ServiceCollection();
string connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=Assessment;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("***********************************************");
Console.WriteLine("*                   Welcome                   *");
Console.WriteLine("***********************************************");
Console.WriteLine("Calculating....");

var stopwatch = Stopwatch.StartNew();

// Load cached data
var cache = TaxDataLoader.Load(connectionString);
services.AddSingleton(cache);

// Register strategies
services.AddSingleton<ITaxCalculationStrategy, ProgressiveTaxStrategy>();
services.AddSingleton<ITaxCalculationStrategy, PercentageTaxStrategy>();
services.AddSingleton<ITaxCalculationStrategy, FlatTaxStrategy>();

// Register factory and services
services.AddSingleton<TaxStrategyFactory>();
services.AddSingleton<TaxCalculationService>();

var serviceProvider = services.BuildServiceProvider();
var taxService = serviceProvider.GetRequiredService<TaxCalculationService>();

var calculations = new List<(int Id, decimal Tax, decimal NetPay)>();

using (var conn = new SqlConnection(connectionString))
{
    conn.Open();
    var cmd = new SqlCommand(
        "SELECT PkTaxCalculationId, FkCountryId, Income FROM TaxCalculation", conn);

    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        int id = reader.GetInt32(0);
        int countryId = reader.GetInt32(1);
        decimal income = reader.GetDecimal(2);

        var result = taxService.Calculate(income, countryId);
        calculations.Add((id, result.Tax, result.NetPay));
    }
}

// Bulk update results
using (var conn = new SqlConnection(connectionString))
{
    conn.Open();

    foreach (var calc in calculations)
    {
        var cmd = new SqlCommand(@"
            UPDATE TaxCalculation
            SET CalculatedTax = @Tax, NetPay = @NetPay
            WHERE PkTaxCalculationId = @Id", conn);

        cmd.Parameters.AddWithValue("@Tax", calc.Tax);
        cmd.Parameters.AddWithValue("@NetPay", calc.NetPay);
        cmd.Parameters.AddWithValue("@Id", calc.Id);

        cmd.ExecuteNonQuery();
    }
}

stopwatch.Stop();
Console.WriteLine($"{calculations.Count} calculations completed in {stopwatch.ElapsedMilliseconds} ms");