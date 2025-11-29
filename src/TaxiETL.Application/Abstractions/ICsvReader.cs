namespace TaxiETL.Application.Abstractions;

public interface ICsvReader<out T>
{
    /// <summary>
    /// Reads rides from a CSV file.
    /// </summary>
    IEnumerable<T> Read(string filePath);
}