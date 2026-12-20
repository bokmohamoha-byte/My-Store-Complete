using System.Security.Cryptography;
using MyStore.Licensing;

namespace SupermarketPos.Tests;

public sealed class LicenseCodeTests
{
    [Fact]
    public void SignedSerialIsValidOnlyForItsBoundMachineAndRejectsTampering()
    {
        using RSA privateKey = RSA.Create(2048);
        string publicKey = privateKey.ExportSubjectPublicKeyInfoPem();
        string machineCode = LicenseCode.GetMachineCode("test-machine-a");
        LicensePayload payload = new(1, Guid.NewGuid(), machineCode, LicenseCode.SupportedStationLimit, DateTime.UtcNow);
        string serial = LicenseCode.CreateSerial(payload, privateKey);

        Assert.True(LicenseCode.TryValidateSerial(serial, machineCode, publicKey, out _));
        Assert.False(LicenseCode.TryValidateSerial(
            serial,
            LicenseCode.GetMachineCode("test-machine-b"),
            publicKey,
            out _));

        string[] parts = serial.Split('.');
        char replacement = parts[1][0] == 'A' ? 'B' : 'A';
        parts[1] = replacement + parts[1][1..];
        Assert.False(LicenseCode.TryValidateSerial(string.Join('.', parts), machineCode, publicKey, out _));
    }
}
