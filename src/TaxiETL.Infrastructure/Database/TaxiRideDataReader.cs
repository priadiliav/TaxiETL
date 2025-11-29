using TaxiETL.Domain.Entities;
using System.Data;

namespace TaxiETL.Infrastructure.Database;

internal class TaxiRideDataReader(IEnumerable<TaxiRide> rides) : IDataReader
{
    private static readonly string[] ColumnNames =
    [
        "PickupDatetime", "DropoffDatetime", "PassengerCount", "TripDistance",
        "StoreAndFwdFlag", "PULocationID", "DOLocationID", "FareAmount", "TipAmount"
    ];

    private readonly IEnumerator<TaxiRide> _enumerator = rides.GetEnumerator();

    public bool Read() => _enumerator.MoveNext();

    public object GetValue(int i)
    {
        var ride = _enumerator.Current;
        return i switch
        {
            0 => ride.PickupDatetime,
            1 => ride.DropoffDatetime,
            2 => ride.PassengerCount,
            3 => ride.TripDistance,
            4 => ride.StoreAndFwdFlag,
            5 => ride.PULocationID,
            6 => ride.DOLocationID,
            7 => ride.FareAmount,
            8 => ride.TipAmount,
            _ => throw new IndexOutOfRangeException()
        };
    }

    public int FieldCount => ColumnNames.Length;
    public string GetName(int i) => ColumnNames[i];
    public int GetOrdinal(string name) => Array.IndexOf(ColumnNames, name);

    public void Dispose() => _enumerator.Dispose();

    // Not implemented - not needed for SqlBulkCopy
    public int Depth => 0;
    public bool IsClosed => false;
    public int RecordsAffected => -1;
    public object this[int i] => GetValue(i);
    public object this[string name] => GetValue(GetOrdinal(name));
    public void Close() { }
    public DataTable GetSchemaTable() => throw new NotImplementedException();
    public bool NextResult() => false;
    public bool GetBoolean(int i) => throw new NotImplementedException();
    public byte GetByte(int i) => throw new NotImplementedException();
    public long GetBytes(int i, long fieldOffset, byte[]? buffer, int bufferoffset, int length) => throw new NotImplementedException();
    public char GetChar(int i) => throw new NotImplementedException();
    public long GetChars(int i, long fieldoffset, char[]? buffer, int bufferoffset, int length) => throw new NotImplementedException();
    public IDataReader GetData(int i) => throw new NotImplementedException();
    public string GetDataTypeName(int i) => throw new NotImplementedException();
    public DateTime GetDateTime(int i) => throw new NotImplementedException();
    public decimal GetDecimal(int i) => throw new NotImplementedException();
    public double GetDouble(int i) => throw new NotImplementedException();
    public Type GetFieldType(int i) => throw new NotImplementedException();
    public float GetFloat(int i) => throw new NotImplementedException();
    public Guid GetGuid(int i) => throw new NotImplementedException();
    public short GetInt16(int i) => throw new NotImplementedException();
    public int GetInt32(int i) => throw new NotImplementedException();
    public long GetInt64(int i) => throw new NotImplementedException();
    public string GetString(int i) => throw new NotImplementedException();
    public int GetValues(object[] values) => throw new NotImplementedException();
    public bool IsDBNull(int i) => false;
}
