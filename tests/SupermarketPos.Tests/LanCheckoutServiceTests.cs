using FluentAssertions;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Infrastructure.Persistence;
using SupermarketPos.LanHost;

namespace SupermarketPos.Tests;

public sealed class LanCheckoutServiceTests
{
    [Fact]
    public async Task RepeatedClientSaleIdReturnsOriginalSaleWithoutDeductingStockAgain()
    {
        using var database = new TestDb();
        Product product = SeedProduct(database);
        var service = CreateService(database.Context);
        var request = new LanSaleRequest(
            Guid.NewGuid(),
            "Cashier",
            10m,
            true,
            [new LanSaleLineRequest(product.Barcode, 1m, null)],
            null,
            false);

        LanSaleResponse first = await service.CheckoutAsync(request, CancellationToken.None);
        LanSaleResponse retry = await service.CheckoutAsync(request, CancellationToken.None);

        retry.ReceiptNo.Should().Be(first.ReceiptNo);
        retry.ClientSaleId.Should().Be(request.ClientSaleId);
        using var verify = database.NewContext();
        verify.Products.Single().StockQuantity.Should().Be(1m);
        verify.Sales.Should().HaveCount(1);
    }

    [Fact]
    public async Task ConcurrentLastItemSalesOnlyAllowOneCheckout()
    {
        using var database = new TestDb();
        Product product = SeedProduct(database, stock: 1m);
        var service = CreateService(database.Context);
        var firstRequest = CreateRequest(product, Guid.NewGuid());
        var secondRequest = CreateRequest(product, Guid.NewGuid());

        async Task<int> CheckoutStatus(LanSaleRequest request)
        {
            try
            {
                await service.CheckoutAsync(request, CancellationToken.None);
                return 200;
            }
            catch (LanCheckoutException exception)
            {
                return exception.StatusCode;
            }
        }

        int[] statusCodes = await Task.WhenAll(CheckoutStatus(firstRequest), CheckoutStatus(secondRequest));

        statusCodes.Count(status => status == 200).Should().Be(1);
        statusCodes.Count(status => status == 409).Should().Be(1);
        using var verify = database.NewContext();
        verify.Products.Single().StockQuantity.Should().Be(0m);
        verify.Sales.Should().HaveCount(1);
    }

    private static Product SeedProduct(TestDb database, decimal stock = 2m)
    {
        var category = new Category("Test");
        database.Context.Categories.Add(category);
        database.Context.SaveChanges();
        var product = new Product("1234567890123", "Item", 10m, 0.20m, Unit.Piece, stock, category.Id);
        database.Context.Products.Add(product);
        database.Context.SaveChanges();
        return product;
    }

    private static LanSaleRequest CreateRequest(Product product, Guid saleId) =>
        new(saleId, "Cashier", 10m, true, [new LanSaleLineRequest(product.Barcode, 1m, null)], null, false);

    private static LanCheckoutService CreateService(PosDbContext context) =>
        new(context, new ReceiptNumberGenerator(context), new NoopReceiptService());

    private sealed class NoopReceiptService : IReceiptService
    {
        public Task<byte[]> RenderPdfAsync(Sale sale, CancellationToken ct = default) =>
            Task.FromResult(Array.Empty<byte>());

        public Task SavePdfAsync(Sale sale, string path, CancellationToken ct = default) =>
            Task.CompletedTask;
    }
}
