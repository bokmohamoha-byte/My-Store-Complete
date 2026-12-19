using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;

namespace SupermarketPos.Application.Abstractions;

public interface ISaleService
{
	Task<Sale> CheckoutAsync(Cart cart, Payment payment, User cashier, CancellationToken ct = default(CancellationToken));
}
