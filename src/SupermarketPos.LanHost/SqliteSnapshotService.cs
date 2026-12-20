using Microsoft.Data.Sqlite;

namespace SupermarketPos.LanHost;

public sealed class SqliteSnapshotService
{
    private readonly string _databasePath;

    public SqliteSnapshotService(string databasePath) => _databasePath = databasePath;

    public async Task<byte[]> CreateSnapshotAsync(CancellationToken cancellationToken)
    {
        string snapshotPath = Path.Combine(Path.GetTempPath(), $"SupermarketPos-{Guid.NewGuid():N}.db");
        try
        {
            var sourceConnectionString = new SqliteConnectionStringBuilder
            {
                DataSource = _databasePath,
                DefaultTimeout = 30
            };
            var destinationConnectionString = new SqliteConnectionStringBuilder
            {
                DataSource = snapshotPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Pooling = false,
                DefaultTimeout = 30
            };

            await using var source = new SqliteConnection(sourceConnectionString.ConnectionString);
            await using var destination = new SqliteConnection(destinationConnectionString.ConnectionString);
            await source.OpenAsync(cancellationToken);
            await destination.OpenAsync(cancellationToken);
            source.BackupDatabase(destination);
            await destination.CloseAsync();
            return await File.ReadAllBytesAsync(snapshotPath, cancellationToken);
        }
        finally
        {
            if (File.Exists(snapshotPath))
            {
                File.Delete(snapshotPath);
            }
        }
    }
}
