using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MyStore.Licensing;

public sealed record LicensePayload(int Version, Guid LicenseId, string MachineCode, int StationLimit, DateTime IssuedAtUtc);

public static class LicenseCode
{
	public const string VerificationPublicKeyPem = """
		-----BEGIN PUBLIC KEY-----
		MIIBojANBgkqhkiG9w0BAQEFAAOCAY8AMIIBigKCAYEAn/jVzlcOxj3aabHq3ehS
		jEjrTEAMv4Mllg9I8Ybp6s9HTMz6Mc4AaqaKk67kU27YZ9R2Bz16mnaR/ECJ6+8U
		M13UBayRkTyEpturLpGFhSMoqFxjOYbUQzW3jA7b0WsQl9cHRbjom43d2k5qzS5/
		T8Jd7B49JfE7K82raV5S2I+StMQtNNnE/aBc9h9OMjt6TYSn9UEgMNgi9AsFaxmP
		DMwLQeI7tIUxXrA//rYeeWZQoCH5DqyZYo73OrJFppvsNHgOoqMqaDo9DSmLzhXo
		1z97YiP/Ngbyg3y+0Pq1etnP4ZIJhocCCqWSpAvq9FGiz8bvH5smFd5EI2PUbnWW
		FCqYVirA3wdPqJKYXEQmZ/DPE2ftKIK5Bh722EwlzQkNK63D/P3XOlW/iKIXR4kZ
		yi/bLZLCPcoQYvyDnhsg8eSUq9Xsa9QGGbgyqJiAG6MeYLSqwTntbgtb5QaBuz7j
		QYRj32vF82/PVsVfmgsJkFT4RH2mN19Xy6YAfXe9bFLRAgMBAAE=
		-----END PUBLIC KEY-----
		""";

	public static string GetMachineCode(string machineIdentity)
	{
		byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes("MyStore:" + machineIdentity.Trim().ToLowerInvariant()));
		return Convert.ToHexString(hash.AsSpan(0, 16));
	}

	public static string CreateSerial(LicensePayload payload, RSA privateKey)
	{
		byte[] data = JsonSerializer.SerializeToUtf8Bytes(payload);
		byte[] signature = privateKey.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		return Base64UrlEncode(data) + "." + Base64UrlEncode(signature);
	}

	public static bool TryValidateSerial(string serial, string machineCode, out string error)
	{
		return TryValidateSerial(serial, machineCode, VerificationPublicKeyPem, out error);
	}

	public static bool TryValidateSerial(string serial, string machineCode, string publicKeyPem, out string error)
	{
		error = "The activation code is invalid.";
		string[] parts = serial.Trim().Split('.');
		if (parts.Length != 2)
		{
			return false;
		}

		try
		{
			byte[] data = Base64UrlDecode(parts[0]);
			byte[] signature = Base64UrlDecode(parts[1]);
			using RSA publicKey = RSA.Create();
			publicKey.ImportFromPem(publicKeyPem);
			if (!publicKey.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
			{
				return false;
			}

			LicensePayload? payload = JsonSerializer.Deserialize<LicensePayload>(data);
			if (payload is null || payload.Version != 1 || payload.LicenseId == Guid.Empty ||
				payload.StationLimit != 4 || !string.Equals(payload.MachineCode, machineCode, StringComparison.Ordinal))
			{
				error = "This activation code belongs to a different computer or is not for a four-station license.";
				return false;
			}

			error = string.Empty;
			return true;
		}
		catch (Exception exception) when (exception is FormatException or JsonException or CryptographicException or ArgumentException)
		{
			return false;
		}
	}

	private static string Base64UrlEncode(byte[] value)
	{
		return Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');
	}

	private static byte[] Base64UrlDecode(string value)
	{
		string base64 = value.Replace('-', '+').Replace('_', '/');
		base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
		return Convert.FromBase64String(base64);
	}
}
