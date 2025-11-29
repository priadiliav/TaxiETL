using System.Diagnostics;
using TaxiETL.Application.Abstractions;
using TaxiETL.Application.Abstractions.Models;
using TaxiETL.Domain.Entities;

namespace TaxiETL.Application.Services;

public class TaxiRideService(
    ICsvReader<TaxiRide> csvReader,
    ICsvWriter<TaxiRide> csvWriter,
    ITaxiRideRepository repository) : ITaxiRideService
{
    public async Task<ImportResponse> ImportAsync(ImportRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            if (!File.Exists(request.SourceFilePath))
            {
                return new ImportResponse
                {
                    Success = false,
                    ErrorMessage = $"File not found: {request.SourceFilePath}"
                };
            }

            var duplicateCount = 0;
            
            csvWriter.Open(request.DuplicatesFilePath);

            try
            {
                var rides = csvReader.Read(request.SourceFilePath);
                var uniqueRides = RemoveDuplicates(rides, duplicate =>
                {
                    csvWriter.Write(duplicate);
                    duplicateCount++;
                });

                await repository.BulkInsertAsync(uniqueRides, request.BatchSize);
            }
            finally
            {
                csvWriter.Close();
            }

            stopwatch.Stop();
            var totalCount = await repository.GetCountAsync();

            return new ImportResponse
            {
                Success = true,
                RowsInserted = totalCount,
                DuplicatesRemoved = duplicateCount,
                Duration = stopwatch.Elapsed
            };
        }
        catch (Exception ex)
        {
            return new ImportResponse
            {
                Success = false,
                ErrorMessage = ex.Message,
                Duration = stopwatch.Elapsed
            };
        }
    }

    /// <summary>
    /// Removes duplicate taxi rides based on pickup datetime, dropoff datetime, and passenger count.
    /// Invokes the onDuplicate action for each duplicate found, allowing store the duplicates
    /// </summary>
    /// <param name="rides"></param>
    /// <param name="onDuplicate"></param>
    /// <returns></returns>
    private static IEnumerable<TaxiRide> RemoveDuplicates(
        IEnumerable<TaxiRide> rides,
        Action<TaxiRide> onDuplicate)
    {
        var seen = new HashSet<(DateTime, DateTime, int)>();

        foreach (var ride in rides)
        {
            ride.Normalize();

            var key = (ride.PickupDatetime, ride.DropoffDatetime, ride.PassengerCount);

            if (seen.Add(key))
            {
                yield return ride;
            }
            else
            {
                onDuplicate(ride);
            }
        }
    }
}
