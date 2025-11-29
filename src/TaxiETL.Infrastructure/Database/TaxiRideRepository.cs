using Microsoft.Data.SqlClient;
using TaxiETL.Application.Abstractions;
using TaxiETL.Domain.Entities;

namespace TaxiETL.Infrastructure.Database;

public class TaxiRideRepository(string connectionString) : ITaxiRideRepository
{
    public async Task BulkInsertAsync(IEnumerable<TaxiRide> rides, int batchSize)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var bulkCopy = new SqlBulkCopy(connection);
        bulkCopy.DestinationTableName = "TaxiRides";
        bulkCopy.BatchSize = batchSize;
        bulkCopy.NotifyAfter = batchSize;
        bulkCopy.SqlRowsCopied += (_, e) 
            => Console.WriteLine($"Inserted {e.RowsCopied} records...");

        bulkCopy.ColumnMappings.Add("PickupDatetime", "PickupDatetime");
        bulkCopy.ColumnMappings.Add("DropoffDatetime", "DropoffDatetime");
        bulkCopy.ColumnMappings.Add("PassengerCount", "PassengerCount");
        bulkCopy.ColumnMappings.Add("TripDistance", "TripDistance");
        bulkCopy.ColumnMappings.Add("StoreAndFwdFlag", "StoreAndFwdFlag");
        bulkCopy.ColumnMappings.Add("PULocationID", "PULocationID");
        bulkCopy.ColumnMappings.Add("DOLocationID", "DOLocationID");
        bulkCopy.ColumnMappings.Add("FareAmount", "FareAmount");
        bulkCopy.ColumnMappings.Add("TipAmount", "TipAmount");

        using var dataReader = new TaxiRideDataReader(rides);
        await bulkCopy.WriteToServerAsync(dataReader);
    }

    public async Task<int> GetCountAsync()
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand("SELECT COUNT(*) FROM TaxiRides", connection);
        var result = await command.ExecuteScalarAsync();
        
        return Convert.ToInt32(result);
    }
}
