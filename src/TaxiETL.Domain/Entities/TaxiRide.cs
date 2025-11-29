using TaxiETL.Domain.Utils;

namespace TaxiETL.Domain.Entities;

public class TaxiRide
{
    public DateTime PickupDatetime { get; set; }
    public DateTime DropoffDatetime { get; set; }
    public int PassengerCount { get; set; }
    public decimal TripDistance { get; set; }
    public string StoreAndFwdFlag { get; set; } = string.Empty;
    public int PULocationID { get; set; }
    public int DOLocationID { get; set; }
    public decimal FareAmount { get; set; }
    public decimal TipAmount { get; set; }

    /// <summary>
    /// Normalizes the TaxiRide data:
    /// - Trims and standardizes StoreAndFwdFlag to "Yes" or "No"
    /// - Converts PickupDatetime and DropoffDatetime from EST to UTC
    /// </summary>
    public void Normalize()
    {
        StoreAndFwdFlag = StoreAndFwdFlag?.Trim() ?? string.Empty;
        
        StoreAndFwdFlag = StoreAndFwdFlag.ToUpperInvariant() switch
        {
            "N" => "No",
            "Y" => "Yes",
            _ => StoreAndFwdFlag
        };
        
        PickupDatetime = DateTimeUtils.ConvertEstToUtc(PickupDatetime);
        DropoffDatetime = DateTimeUtils.ConvertEstToUtc(DropoffDatetime);
    }
}
