using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Infrastructure;
using SupermarketPos.Infrastructure.Persistence;
using SupermarketPos.LanHost;
using MyStore.Licensing;

if (args.Length > 0 && args[0] == "--hold-sale")
{
	await HoldSaleAsync(args[1], args[2], args[3]);
	return;
}

string testDirectory = Path.Combine(Path.GetTempPath(), "MyStore-LanTests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(testDirectory);
int passed = 0;
try
{
	TestSignedMachineLicense();
	Console.WriteLine("[PASS] Signed serial validates only on its registered computer and rejects tampering.");
	passed++;

	await TestLastItemConcurrencyAsync(Path.Combine(testDirectory, "concurrency.db"));
	Console.WriteLine("[PASS] Concurrent last-item sale: only one checkout succeeds.");
	passed++;

	await TestIdempotentRetryAsync(Path.Combine(testDirectory, "retry.db"));
	Console.WriteLine("[PASS] Same client GUID retry returns the original sale without another stock deduction.");
	passed++;

	await TestProcessDeathRollbackAsync(Path.Combine(testDirectory, "crash.db"), testDirectory);
	Console.WriteLine("[PASS] Killing a process after stock update rolls back stock and sale rows.");
	passed++;

	Console.WriteLine($"Passed {passed} LAN transaction tests.");
}
finally
{
	Directory.Delete(testDirectory, recursive: true);
}

static async Task TestLastItemConcurrencyAsync(string databasePath)
{
	using ServiceProvider provider = await CreateDatabaseAsync(databasePath, "1000000000001", 1m);
	LanSaleRequest first = CreateRequest(Guid.NewGuid(), "1000000000001", 1m);
	LanSaleRequest second = CreateRequest(Guid.NewGuid(), "1000000000001", 1m);

	Task<int> firstResult = CaptureStatusAsync(provider, first);
	Task<int> secondResult = CaptureStatusAsync(provider, second);
	int[] statuses = await Task.WhenAll(firstResult, secondResult);
	Assert(statuses.Count(status => status == 200) == 1, "Exactly one sale should succeed.");
	Assert(statuses.Count(status => status == 409) == 1, "The competing sale should report insufficient stock.");

	(decimal stock, int sales) = await ReadStateAsync(provider, "1000000000001");
	Assert(stock == 0m && sales == 1, "Concurrent sale must leave zero stock and exactly one sale.");
}

static void TestSignedMachineLicense()
{
	using RSA privateKey = RSA.Create(2048);
	string machineCode = LicenseCode.GetMachineCode("test-machine-a");
	LicensePayload payload = new(1, Guid.NewGuid(), machineCode, 4, DateTime.UtcNow);
	string serial = LicenseCode.CreateSerial(payload, privateKey);
	string publicKey = privateKey.ExportSubjectPublicKeyInfoPem();
	Assert(LicenseCode.TryValidateSerial(serial, machineCode, publicKey, out _), "Valid signed activation should pass.");
	Assert(!LicenseCode.TryValidateSerial(serial, LicenseCode.GetMachineCode("test-machine-b"), publicKey, out _),
		"Activation must not work on another computer.");

	string[] parts = serial.Split('.');
	char first = parts[1][0];
	parts[1] = (first == 'A' ? "B" : "A") + parts[1][1..];
	Assert(!LicenseCode.TryValidateSerial(string.Join('.', parts), machineCode, publicKey, out _),
		"Modified signatures must fail validation.");
}

static async Task TestIdempotentRetryAsync(string databasePath)
{
	using ServiceProvider provider = await CreateDatabaseAsync(databasePath, "1000000000002", 2m);
	LanSaleRequest request = CreateRequest(Guid.NewGuid(), "1000000000002", 1m);
	LanSaleResponse first = await CheckoutAsync(provider, request);
	LanSaleResponse retry = await CheckoutAsync(provider, request);

	Assert(first.ReceiptNo == retry.ReceiptNo, "Retry should return the original receipt.");
	Assert(first.ClientSaleId == retry.ClientSaleId, "Retry should return the original client GUID.");
	(decimal stock, int sales) = await ReadStateAsync(provider, "1000000000002");
	Assert(stock == 1m && sales == 1, "Retry must not deduct stock or add another sale.");
}

static async Task TestProcessDeathRollbackAsync(string databasePath, string testDirectory)
{
	using ServiceProvider provider = await CreateDatabaseAsync(databasePath, "1000000000003", 1m);
	string readyPath = Path.Combine(testDirectory, "transaction-open.signal");
	string executable = Environment.ProcessPath ?? throw new InvalidOperationException("Current process path is unavailable.");
	ProcessStartInfo startInfo = new(executable)
	{
		UseShellExecute = false,
		RedirectStandardOutput = true,
		RedirectStandardError = true
	};
	if (Path.GetFileNameWithoutExtension(executable).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
	{
		startInfo.ArgumentList.Add(typeof(Program).Assembly.Location);
	}
	startInfo.ArgumentList.Add("--hold-sale");
	startInfo.ArgumentList.Add(databasePath);
	startInfo.ArgumentList.Add("1000000000003");
	startInfo.ArgumentList.Add(readyPath);

	using Process process = Process.Start(startInfo)
		?? throw new InvalidOperationException("Could not start crash-test child process.");
	try
	{
		DateTime deadline = DateTime.UtcNow.AddSeconds(15);
		while (!File.Exists(readyPath) && !process.HasExited && DateTime.UtcNow < deadline)
		{
			await Task.Delay(50);
		}

		if (!File.Exists(readyPath))
		{
			string error = await process.StandardError.ReadToEndAsync();
			throw new InvalidOperationException($"Child did not reach the in-transaction pause. Exit={process.ExitCode}. {error}");
		}

		process.Kill(entireProcessTree: true);
		await process.WaitForExitAsync();
	}
	finally
	{
		if (!process.HasExited)
		{
			process.Kill(entireProcessTree: true);
			await process.WaitForExitAsync();
		}
	}

	(decimal stock, int sales) = await ReadStateAsync(provider, "1000000000003");
	Assert(stock == 1m && sales == 0, "Uncommitted stock deduction and sale must both roll back after process death.");
}

static async Task HoldSaleAsync(string databasePath, string barcode, string signalPath)
{
	ServiceCollection services = new();
	services.AddPos(databasePath);
	using ServiceProvider provider = services.BuildServiceProvider();
	await using AsyncServiceScope scope = provider.CreateAsyncScope();
	LanCheckoutService service = CreateCheckoutService(scope.ServiceProvider, async ct =>
	{
		await File.WriteAllTextAsync(signalPath, "stock updated inside open transaction", ct);
		await Task.Delay(Timeout.Infinite, ct);
	});

	await service.CheckoutAsync(CreateRequest(Guid.NewGuid(), barcode, 1m), CancellationToken.None);
	throw new InvalidOperationException("Crash-test child unexpectedly completed its sale.");
}

static async Task<ServiceProvider> CreateDatabaseAsync(string databasePath, string barcode, decimal stock)
{
	ServiceCollection services = new();
	services.AddPos(databasePath);
	ServiceProvider provider = services.BuildServiceProvider();
	await using AsyncServiceScope scope = provider.CreateAsyncScope();
	await DependencyInjection.InitializeDatabaseAsync(scope.ServiceProvider);
	PosDbContext db = scope.ServiceProvider.GetRequiredService<PosDbContext>();
	await db.Products.AddAsync(new Product(barcode, "Test product", 5m, 0m, Unit.Piece, stock, 1));
	await db.SaveChangesAsync();
	return provider;
}

static LanCheckoutService CreateCheckoutService(
	IServiceProvider services,
	Func<CancellationToken, Task>? afterStockDeducted = null)
{
	return new LanCheckoutService(
		services.GetRequiredService<PosDbContext>(),
		services.GetRequiredService<IProductRepository>(),
		services.GetRequiredService<IReceiptNumberGenerator>(),
		services.GetRequiredService<IReceiptService>(),
		afterStockDeducted);
}

static async Task<LanSaleResponse> CheckoutAsync(IServiceProvider provider, LanSaleRequest request)
{
	await using AsyncServiceScope scope = provider.CreateAsyncScope();
	return await CreateCheckoutService(scope.ServiceProvider).CheckoutAsync(request, CancellationToken.None);
}

static async Task<int> CaptureStatusAsync(IServiceProvider provider, LanSaleRequest request)
{
	try
	{
		await CheckoutAsync(provider, request);
		return 200;
	}
	catch (LanCheckoutException exception)
	{
		return exception.StatusCode;
	}
}

static async Task<(decimal Stock, int Sales)> ReadStateAsync(IServiceProvider provider, string barcode)
{
	await using AsyncServiceScope scope = provider.CreateAsyncScope();
	PosDbContext db = scope.ServiceProvider.GetRequiredService<PosDbContext>();
	decimal stock = await db.Products.AsNoTracking()
		.Where(product => product.Barcode == barcode)
		.Select(product => product.StockQuantity)
		.SingleAsync();
	int sales = await db.Sales.CountAsync();
	return (stock, sales);
}

static LanSaleRequest CreateRequest(Guid id, string barcode, decimal quantity)
{
	return new LanSaleRequest(
		id,
		"Automated test",
		5m * quantity,
		new[] { new LanSaleLineRequest(barcode, quantity, null) },
		null,
		false);
}

static void Assert(bool condition, string message)
{
	if (!condition)
	{
		throw new InvalidOperationException(message);
	}
}
