using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using TaxiETL.Application.Abstractions;
using TaxiETL.Domain.Entities;

namespace TaxiETL.Infrastructure.Csv;

public class TaxiRideCsvReader : ICsvReader<TaxiRide>
{
    public IEnumerable<TaxiRide> Read(string filePath)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);
        
        csv.Context.RegisterClassMap<TaxiRideMap>();

        foreach (var record in csv.GetRecords<TaxiRide>())
        {
            yield return record;
        }
    }
}