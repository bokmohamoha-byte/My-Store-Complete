using System.Collections.Generic;
using System.Linq;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Domain.Pricing;

public sealed class Cart
{
	private readonly List<CartLine> _lines = new List<CartLine>();

	public IReadOnlyList<CartLine> Lines => _lines;

	public Discount? CartDiscount { get; private set; }

	public bool IsEmpty => _lines.Count == 0;

	public decimal ItemCount => _lines.Sum((CartLine l) => (l.Product.Unit != Unit.Piece) ? 1m : l.Quantity);

	public CartLine AddOrIncrement(Product product, decimal quantity)
	{
		if (product == null)
		{
			throw new DomainException("Product is required.");
		}
		CartLine cartLine = _lines.FirstOrDefault((CartLine l) => l.Product.Id == product.Id && product.Id != 0) ?? _lines.FirstOrDefault((CartLine l) => l.Product == product);
		if (cartLine != null)
		{
			cartLine.Increment(quantity);
			return cartLine;
		}
		CartLine cartLine2 = new CartLine(product, quantity);
		_lines.Add(cartLine2);
		return cartLine2;
	}

	public void Remove(CartLine line)
	{
		_lines.Remove(line);
	}

	public void Clear()
	{
		_lines.Clear();
		CartDiscount = null;
	}

	public void ApplyCartDiscount(Discount? discount)
	{
		CartDiscount = discount;
	}
}
