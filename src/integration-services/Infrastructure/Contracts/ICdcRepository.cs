using integration_services.Infrastructure.Cdc;

namespace integration_services.Infrastructure.Contracts;

public interface ICdcRepository
{
    Task<IEnumerable<CdcChangeRecord>> GetChangesAsync(
        string tableName,
        byte[] fromLsn,
        byte[] toLsn);

    Task<byte[]?> GetMinLsnAsync(string tableName);
}