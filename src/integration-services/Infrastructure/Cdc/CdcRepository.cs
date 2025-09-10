using Dapper;
using Microsoft.Data.SqlClient;

namespace integration_services.Infrastructure.Cdc;

public class CdcRepository(string connectionString)
{
    public async Task<IEnumerable<CdcChangeRecord>> GetChangesAsync(
        string tableName,
        byte[] fromLsn,
        byte[] toLsn)
    {
        await using var connection = new SqlConnection(connectionString);

        var sql = $@"
            SELECT 
                __$operation AS __Operation,
                __$seqval AS __SequenceValue,
                __$update_mask AS __UpdateMask,
                *
            FROM cdc.fn_cdc_get_all_changes_{tableName}(@from_lsn, @to_lsn, 'all')
            ORDER BY __$seqval";

        var changes = await connection.QueryAsync<dynamic>(sql, new
        {
            from_lsn = fromLsn,
            to_lsn = toLsn
        });

        return changes.Select(MapToCdcRecord);
    }

    public async Task<byte[]?> GetMinLsnAsync(string tableName)
    {
        await using var connection = new SqlConnection(connectionString);

        var result = await connection.QuerySingleOrDefaultAsync<byte[]?>(
            $"SELECT sys.fn_cdc_get_min_lsn('{tableName}')");

        return result;
    }

    public async Task<byte[]?> GetMaxLsnAsync()
    {
        await using var connection = new SqlConnection(connectionString);

        var result = await connection.QuerySingleOrDefaultAsync<byte[]?>(
            "SELECT sys.fn_cdc_get_max_lsn()");

        return result;
    }

    public async Task<byte[]?> GetMaxLsnAsync(string tableName)
    {
        await using var connection = new SqlConnection(connectionString);

        var result = await connection.QuerySingleOrDefaultAsync<byte[]?>(
            $"SELECT MAX(__$seqval) as MaxLsn FROM cdc.{tableName}_CT");

        return result;
    }

    private CdcChangeRecord MapToCdcRecord(dynamic row)
    {
        var record = new CdcChangeRecord
        {
            Operation = (CdcOperation)row.__Operation,
            Lsn = row.__SequenceValue,
            UpdateMask = row.__UpdateMask
        };

        var properties = (IDictionary<string, object>)row;

        foreach (var prop in properties)
        {
            if (!IsCdcSystemColumn(prop.Key))
            {
                record.Data[prop.Key] = prop.Value;
            }
        }

        return record;
    }

    private static bool IsCdcSystemColumn(string columnName)
    {
        return columnName.StartsWith("__");
    }
}

public enum CdcOperation
{
    Delete = 1, // __$operation = 1
    Insert = 2, // __$operation = 2  
    UpdateBefore = 3, // __$operation = 3 (old values)
    UpdateAfter = 4 // __$operation = 4 (new values)
}

public class CdcChangeRecord
{
    public CdcOperation Operation { get; set; } // __$operation (1=Delete, 2=Insert, 3=Update Before, 4=Update After)
    public byte[] Lsn { get; set; } // __$seqval (Log Sequence Number)
    public byte[]? UpdateMask { get; set; } // __$update_mask (which columns changed)
    public Dictionary<string, object> Data { get; set; } = new();
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}