namespace SupermarketPos.Application.Abstractions;

public interface IBarcodeService
{
	string Normalize(string raw);

	bool IsWeightBarcode(string code);

	WeightBarcode? ParseWeight(string code);

	int Ean13CheckDigit(string twelveDigits);
}
