using System.Globalization;
using CsvHelper;
using TaxiETL.Application.Abstractions;
using TaxiETL.Domain.Entities;

namespace TaxiETL.Infrastructure.Csv;

public class TaxiRideCsvWriter : ICsvWriter<TaxiRide>
{
    private StreamWriter? _streamWriter;
    private CsvWriter? _csvWriter;

    public void Open(string filePath)
    {
        _streamWriter = new StreamWriter(filePath);
        _csvWriter = new CsvWriter(_streamWriter, CultureInfo.InvariantCulture);
        _csvWriter.WriteHeader<TaxiRide>();
        _csvWriter.NextRecord();
    }

    public void Write(TaxiRide ride)
    {
        _csvWriter!.WriteRecord(ride);
        _csvWriter.NextRecord();
    }

    public void Close()
    {
        _csvWriter?.Dispose();
        _streamWriter?.Dispose();
    }
}
