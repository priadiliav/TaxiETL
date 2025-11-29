using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaxiETL.Application.Abstractions;
using TaxiETL.Application.Abstractions.Models;
using TaxiETL.Application.Services;
using TaxiETL.Domain.Entities;
using TaxiETL.Infrastructure.Csv;
using TaxiETL.Infrastructure.Database;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var settings = new ImportRequest
{
    SourceFilePath = configuration["Settings:SourceFilePath"] ?? "data.csv",
    DuplicatesFilePath = configuration["Settings:DuplicatesFilePath"] ?? "duplicates.csv",
    BatchSize = int.Parse(configuration["Settings:BatchSize"] ?? "10000")
};

var services = new ServiceCollection();
services.AddSingleton<ICsvReader<TaxiRide>, TaxiRideCsvReader>();
services.AddTransient<ICsvWriter<TaxiRide>, TaxiRideCsvWriter>();
services.AddSingleton<ITaxiRideRepository>(_ 
    => new TaxiRideRepository(configuration.GetConnectionString("TaxiDb")!));
services.AddTransient<ITaxiRideService, TaxiRideService>();

var serviceProvider = services.BuildServiceProvider();
var importService = serviceProvider.GetRequiredService<ITaxiRideService>();

Console.WriteLine("Import setings:");
Console.WriteLine($"- Source file: {settings.SourceFilePath}");
Console.WriteLine($"- Duplicates file: {settings.DuplicatesFilePath}");
Console.WriteLine($"- Batch size: {settings.BatchSize}");

Console.WriteLine();
Console.WriteLine("- Starting import...");
Console.WriteLine();

var result = await importService.ImportAsync(settings);
if (result.Success)
{
    Console.WriteLine("Import completed:");
    Console.WriteLine($"- Total rows in database: {result.RowsInserted}");
    Console.WriteLine($"- Duplicates removed: {result.DuplicatesRemoved}");
    Console.WriteLine($"- Duplicates written to: {settings.DuplicatesFilePath}");
    Console.WriteLine($"- Duration: {result.Duration.TotalSeconds:F2} seconds");
    return 0;
}

Console.WriteLine("=== Import Failed ===");
Console.WriteLine($"Error: {result.ErrorMessage}");
return 1;
