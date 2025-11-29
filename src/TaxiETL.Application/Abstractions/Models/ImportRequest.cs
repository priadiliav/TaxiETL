namespace TaxiETL.Application.Abstractions.Models;

public class ImportRequest
{
    /// <summary>
    /// Path to the source CSV file containing taxi ride data.
    /// </summary>
    public required string SourceFilePath { get; init; }
    
    /// <summary>
    /// Path to the CSV file where duplicate records will be logged.
    /// </summary>
    public required string DuplicatesFilePath { get; init; }
    
    /// <summary>
    /// Number of records to process in each batch during import.
    /// </summary>
    public int BatchSize { get; init; } = 10000;
}
