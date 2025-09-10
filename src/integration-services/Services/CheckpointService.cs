using Dapper;
using Microsoft.Data.SqlClient;

namespace integration_services.Services;

public class CheckpointService(string connectionString)
{
    public async Task SaveCheckpointAsync(string tableName, byte[]? lsn)
    {
        if (lsn == null)
        {
            return;
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.ExecuteAsync(@$"
            MERGE cdc.CdcCheckpoints AS target
            USING (SELECT '{tableName}' as TableName, @lsn as LastProcessedLsn) AS source
            ON target.TableName = source.TableName
            WHEN MATCHED THEN UPDATE SET 
                LastProcessedLsn = source.LastProcessedLsn,
                UpdatedAt = GETUTCDATE()
            WHEN NOT MATCHED THEN INSERT (TableName, LastProcessedLsn, UpdatedAt) 
                VALUES (source.TableName, source.LastProcessedLsn, GETUTCDATE());",
            new { lsn });
    }

    public async Task<byte[]?> GetLastCheckpointAsync(string tableName)
    {
        await using var connection = new SqlConnection(connectionString);

        return await connection.QuerySingleOrDefaultAsync<byte[]?>(
            $"SELECT LastProcessedLsn FROM cdc.CdcCheckpoints WHERE TableName = '{tableName}'");
    }
}