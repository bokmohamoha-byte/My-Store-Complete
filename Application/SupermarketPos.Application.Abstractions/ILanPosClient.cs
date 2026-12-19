using System.Threading;
using System.Threading.Tasks;

namespace SupermarketPos.Application.Abstractions;

public interface ILanPosClient
{
	Task<LanCatalogDto> GetCatalogAsync(CancellationToken ct = default);

	Task<LanCheckoutResult> CheckoutAsync(LanSaleRequest request, CancellationToken ct = default);

	Task DownloadSnapshotAsync(string destinationPath, CancellationToken ct = default);
}
