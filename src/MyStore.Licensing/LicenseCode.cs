using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MyStore.Licensing;

public sealed record LicensePayload(int Version, Guid LicenseId, string MachineCode, int StationLimit, DateTime IssuedAtUtc);

public static class LicenseCode
{
    public const int SupportedStationLimit = 4;

    public const string VerificationPublicKeyPem = """
        -----BEGIN PUBLIC KEY-----
        MIIBojANBgkqhkiG9w0BAQEFAAOCAY8AMIIBigKCAYEAtS2m+P0Q3Vq1vynAH5zo
        2lmMTGtK6kD7YVbhiNLK0PzXeBb+pTOtRx1aw9Rc1bWCsr9VTuvgJARQPGH40Z5A
        +aHPTdhbMPw3Ukv+dP0SIJ9iN7YnCFflv0v3CiUPEHXRKgyDdQW0nNWliScn0e92
        kc0ZBEOgjZxWVtjJwUQG6YbfWQ54uIFXjDZQF4xyZDYetl18+pokb+AHvUXcHcRm
        nDrV59SUnhbkx6w52VTdMAoJyicrf/nEaEnJ20CLqzfQAl0sFcFJGeGA4QVbyaQV
        Gkbdm2J3eUv0+crUy63XsObseL8D+C2oW8Zn1iaRRyGsRc9Uaa8ksolNB5J3e25L
        WS6dNHkkdZ7l7sbAZCW+vVFmAYn6yHcaKbDX+0PcXJBCoUdkPjD+zuYxQaMa+oQ8
        H2Zam0hWkGrlf02OnLRuo4uPKvp2lxU3oJDEbd4E9rTzpqrSVEduM9OrF4wnN+eJ
        k+Hxor9WxV/j4NtsXiTyodOk04sMg3oCtdLLzUYi8KjbAgMBAAE=
        -----END PUBLIC KEY-----
        """;

    public static string GetMachineCode(string machineIdentity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(machineIdentity);
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes("MyStore:" + machineIdentity.Trim().ToLowerInvariant()));
        return Convert.ToHexString(hash.AsSpan(0, 16));
    }

    public static string CreateSerial(LicensePayload payload, RSA privateKey)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(privateKey);
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(payload);
        byte[] signature = privateKey.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Base64UrlEncode(data) + "." + Base64UrlEncode(signature);
    }

    public static bool TryValidateSerial(string? serial, string machineCode, out string error)
    {
        return TryValidateSerial(serial, machineCode, VerificationPublicKeyPem, out error);
    }

    public static bool TryValidateSerial(string? serial, string machineCode, string publicKeyPem, out string error)
    {
        error = "The activation code is invalid.";
        if (string.IsNullOrWhiteSpace(serial) || string.IsNullOrWhiteSpace(machineCode))
        {
            return false;
        }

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
                payload.StationLimit != SupportedStationLimit ||
                !string.Equals(payload.MachineCode, machineCode, StringComparison.Ordinal))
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

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string value)
    {
        string base64 = value.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
        return Convert.FromBase64String(base64);
    }
}
