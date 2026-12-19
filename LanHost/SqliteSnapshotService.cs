using Microsoft.Data.Sqlite;

namespace SupermarketPos.LanHost;

public sealed class SqliteSnapshotService
{
	private readonly string _databasePath;

	public SqliteSnapshotService(string databasePath)
	{
		_databasePath = databasePath;
	}

	public async Task<byte[]> CreateSnapshotAsync(CancellationToken ct)
	{
		string snapshotPath = Path.Combine(Path.GetTempPath(), $"SupermarketPos-{Guid.NewGuid():N}.db");
		try
		{
			SqliteConnectionStringBuilder sourceConnectionString = new()
			{
				DataSource = _databasePath,
				DefaultTimeout = 30
			};
			SqliteConnectionStringBuilder destinationConnectionString = new()
			{
				DataSource = snapshotPath,
				Mode = SqliteOpenMode.ReadWriteCreate,
				Pooling = false,
				DefaultTimeout = 30
			};

			await using SqliteConnection source = new(sourceConnectionString.ConnectionString);
			await using SqliteConnection destination = new(destinationConnectionString.ConnectionString);
			await source.OpenAsync(ct);
			await destination.OpenAsync(ct);
			source.BackupDatabase(destination);
			await destination.CloseAsync();
			return await File.ReadAllBytesAsync(snapshotPath, ct);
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
