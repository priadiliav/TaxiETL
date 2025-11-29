namespace TaxiETL.Application.Abstractions;

public interface ICsvWriter<in T>
{
    /// <summary>
    /// Writes a ride to the CSV file.
    /// </summary>
    void Write(T ride);
    
    /// <summary>
    /// Opens a CSV file for writing.
    /// </summary>
    void Open(string filePath);
    
    /// <summary>
    /// Closes the CSV file.
    /// </summary>
    void Close();
}
