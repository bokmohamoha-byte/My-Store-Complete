using System.Security.Cryptography;
using System.Text.Json;
using MyStore.Licensing;

Console.WriteLine("My Store offline license issuer (four stations per license)");
Console.Write("Private signing key PEM path: ");
string? privateKeyPath = Console.ReadLine();
Console.Write("License registry JSON path (keep this file private with the key): ");
string? registryPath = Console.ReadLine();
Console.Write("Computer code shown by My Store: ");
string? machineCodeInput = Console.ReadLine();

if (string.IsNullOrWhiteSpace(privateKeyPath) || string.IsNullOrWhiteSpace(registryPath) ||
    !File.Exists(privateKeyPath) || string.IsNullOrWhiteSpace(machineCodeInput))
{
    Console.Error.WriteLine("A valid private-key path, registry path, and computer code are required.");
    return 1;
}

string machineCode = machineCodeInput.Trim().ToUpperInvariant();
if (machineCode.Length != 32 || !machineCode.All(Uri.IsHexDigit))
{
    Console.Error.WriteLine("The computer code format is invalid.");
    return 1;
}

IssuerRegistry registry;
if (File.Exists(registryPath))
{
    registry = JsonSerializer.Deserialize<IssuerRegistry>(File.ReadAllText(registryPath))
        ?? throw new InvalidDataException("The license registry file is invalid.");
}
else
{
    registry = new IssuerRegistry(Guid.NewGuid(), []);
}

IssuedStation? station = registry.Stations.SingleOrDefault(item =>
    string.Equals(item.MachineCode, machineCode, StringComparison.Ordinal));
DateTime issuedAtUtc = station?.IssuedAtUtc ?? DateTime.UtcNow;
if (station is null && registry.Stations.Count >= LicenseCode.SupportedStationLimit)
{
    Console.Error.WriteLine("This license already has four activated computers.");
    return 1;
}

using RSA privateKey = RSA.Create();
privateKey.ImportFromPem(File.ReadAllText(privateKeyPath));
LicensePayload payload = new(1, registry.LicenseId, machineCode, LicenseCode.SupportedStationLimit, issuedAtUtc);
string serial = LicenseCode.CreateSerial(payload, privateKey);
if (!LicenseCode.TryValidateSerial(serial, machineCode, out string validationError))
{
    Console.Error.WriteLine($"The private key does not match the application key: {validationError}");
    return 1;
}

if (station is null)
{
    registry.Stations.Add(new IssuedStation(machineCode, issuedAtUtc));
    string fullPath = Path.GetFullPath(registryPath);
    string? directory = Path.GetDirectoryName(fullPath);
    if (directory is not null)
    {
        Directory.CreateDirectory(directory);
    }

    string tempPath = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
    File.WriteAllText(tempPath, JsonSerializer.Serialize(registry, new JsonSerializerOptions { WriteIndented = true }));
    File.Move(tempPath, fullPath, overwrite: true);
}

Console.WriteLine();
Console.WriteLine("Activation code (send this code only to the matching computer):");
Console.WriteLine(serial);
return 0;

internal sealed record IssuerRegistry(Guid LicenseId, List<IssuedStation> Stations);
internal sealed record IssuedStation(string MachineCode, DateTime IssuedAtUtc);
