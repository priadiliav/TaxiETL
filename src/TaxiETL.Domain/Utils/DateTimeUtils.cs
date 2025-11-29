namespace TaxiETL.Domain.Utils;

public static class DateTimeUtils
{
    private static readonly Lazy<TimeZoneInfo> EasternTimeZone = new(GetEasternTimeZone);
    
    /// <summary>
    /// Converts a DateTime from Eastern Standard Time (EST) to Coordinated Universal Time (UTC).
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static DateTime ConvertEstToUtc(DateTime dateTime)
    {
        return TimeZoneInfo.ConvertTimeToUtc(dateTime, EasternTimeZone.Value);
    }

    /// <summary>
    /// Gets the Eastern Time ZoneInfo, handling different OS identifiers.
    /// </summary>
    /// <returns></returns>
    private static TimeZoneInfo GetEasternTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        }
    }
}