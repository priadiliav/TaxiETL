using TaxiETL.Application.Abstractions.Models;

namespace TaxiETL.Application.Abstractions;

public interface ITaxiRideService
{
    /// <summary>
    /// Imports taxi ride data based on the provided request with settings,
    /// and returns an import response. 
    /// </summary>
    Task<ImportResponse> ImportAsync(ImportRequest request);
}