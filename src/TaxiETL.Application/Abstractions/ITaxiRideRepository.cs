using TaxiETL.Domain.Entities;

namespace TaxiETL.Application.Abstractions;

public interface ITaxiRideRepository
{
    /// <summary>
    /// Bulk insert taxi rides in batches.
    /// </summary>
    Task BulkInsertAsync(IEnumerable<TaxiRide> rides, int batchSize);
    
    /// <summary>
    /// Get the total count of taxi rides.
    /// </summary>
    Task<int> GetCountAsync();
}
