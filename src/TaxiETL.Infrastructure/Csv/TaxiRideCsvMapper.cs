using CsvHelper.Configuration;
using TaxiETL.Domain.Entities;

namespace TaxiETL.Infrastructure.Csv;

internal sealed class TaxiRideMap : ClassMap<TaxiRide>
{
    public TaxiRideMap()
    {
        Map(m => m.PickupDatetime).Name("tpep_pickup_datetime");
        Map(m => m.DropoffDatetime).Name("tpep_dropoff_datetime");
        Map(m => m.PassengerCount).Name("passenger_count").Default(0);
        Map(m => m.TripDistance).Name("trip_distance").Default(0);
        Map(m => m.StoreAndFwdFlag).Name("store_and_fwd_flag").Default(string.Empty);
        Map(m => m.PULocationID).Name("PULocationID").Default(0);
        Map(m => m.DOLocationID).Name("DOLocationID").Default(0);
        Map(m => m.FareAmount).Name("fare_amount").Default(0);
        Map(m => m.TipAmount).Name("tip_amount").Default(0);
    }
}
