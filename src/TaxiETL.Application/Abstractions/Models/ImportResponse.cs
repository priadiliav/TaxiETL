namespace TaxiETL.Application.Abstractions.Models;

public class ImportResponse
{
    /// <summary>
    /// Indicates whether the import operation was successful.
    /// </summary>
    public bool Success { get; init; }
    
    /// <summary>
    /// Number of rows successfully inserted into the database.
    /// </summary>
    public int RowsInserted { get; init; }
    
    /// <summary>
    /// Number of duplicate records that were identified and removed.
    /// </summary>
    public int DuplicatesRemoved { get; init; }
    
    /// <summary>
    /// Total duration of the import operation.
    /// </summary>
    public TimeSpan Duration { get; init; }
    
    /// <summary>
    /// Error message in case the import operation failed.
    /// </summary>
    public string? ErrorMessage { get; init; }
}
