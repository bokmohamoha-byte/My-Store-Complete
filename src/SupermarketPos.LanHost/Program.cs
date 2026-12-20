using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Infrastructure;
using SupermarketPos.Infrastructure.Persistence;
using SupermarketPos.LanHost;

string hostToken = Environment.GetEnvironmentVariable("POS_HOST_TOKEN")
    ?? throw new InvalidOperationException("Set POS_HOST_TOKEN to a private random token of at least 32 characters.");
string backupToken = Environment.GetEnvironmentVariable("POS_BACKUP_TOKEN") ?? string.Empty;
if (hostToken.Length < 32)
{
    throw new InvalidOperationException("POS_HOST_TOKEN must contain at least 32 characters.");
}

string dbPath = Environment.GetEnvironmentVariable("POS_DB_PATH") ?? DependencyInjection.DefaultDbPath();
string urls = Environment.GetEnvironmentVariable("POS_HOST_URLS") ?? "http://0.0.0.0:5180";

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(urls);
builder.Services.AddPos(dbPath);
builder.Services.AddScoped<LanCheckoutService>();
builder.Services.AddSingleton(new SqliteSnapshotService(dbPath));

var app = builder.Build();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        string supplied = context.Request.Headers["X-POS-Token"].ToString();
        byte[] expectedBytes = Encoding.UTF8.GetBytes(hostToken);
        byte[] suppliedBytes = Encoding.UTF8.GetBytes(supplied);
        if (expectedBytes.Length != suppliedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
    }

    await next();
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/catalog", async (PosDbContext db, CancellationToken cancellationToken) =>
{
    LanCategoryDto[] categories = await db.Categories
        .AsNoTracking()
        .OrderBy(category => category.Name)
        .Select(category => new LanCategoryDto(category.Id, category.Name))
        .ToArrayAsync(cancellationToken);

    LanProductDto[] products = await db.Products
        .AsNoTracking()
        .Include(product => product.Category)
        .OrderBy(product => product.Name)
        .Select(product => new LanProductDto(
            product.Id,
            product.Barcode,
            product.Name,
            product.UnitPrice,
            product.VatRate,
            product.Unit,
            product.StockQuantity,
            product.CategoryId,
            product.Category!.Name))
        .ToArrayAsync(cancellationToken);

    return Results.Ok(new LanCatalogDto(categories, products));
});
app.MapGet("/api/backup", async (HttpContext context, SqliteSnapshotService snapshots, CancellationToken cancellationToken) =>
{
    if (backupToken.Length < 32)
    {
        return Results.Problem("Host snapshot service is not configured.", statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    string supplied = context.Request.Headers["X-POS-Backup-Token"].ToString();
    byte[] expectedBytes = Encoding.UTF8.GetBytes(backupToken);
    byte[] suppliedBytes = Encoding.UTF8.GetBytes(supplied);
    if (expectedBytes.Length != suppliedBytes.Length ||
        !CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes))
    {
        return Results.Unauthorized();
    }

    byte[] snapshot = await snapshots.CreateSnapshotAsync(cancellationToken);
    return Results.File(snapshot, "application/vnd.sqlite3", "host-backup.db");
});
app.MapPost("/api/sales", async (LanSaleRequest request, LanCheckoutService checkout, CancellationToken cancellationToken) =>
{
    try
    {
        return Results.Ok(await checkout.CheckoutAsync(request, cancellationToken));
    }
    catch (LanCheckoutException exception)
    {
        return Results.Problem(exception.Message, statusCode: exception.StatusCode);
    }
});

using (IServiceScope scope = app.Services.CreateScope())
{
    PosDbContext db = scope.ServiceProvider.GetRequiredService<PosDbContext>();
    await db.Database.OpenConnectionAsync();
    await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
    await db.Database.ExecuteSqlRawAsync("PRAGMA busy_timeout=30000;");
    await db.Database.ExecuteSqlRawAsync("PRAGMA synchronous=FULL;");
    await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher>());
}

await app.RunAsync();
