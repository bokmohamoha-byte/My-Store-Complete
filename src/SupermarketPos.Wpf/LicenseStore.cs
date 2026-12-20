using System.IO;
using Microsoft.Win32;
using MyStore.Licensing;

namespace SupermarketPos.Wpf;

internal static class LicenseStore
{
    public static string MachineCode => LicenseCode.GetMachineCode(GetMachineIdentity());

    public static bool IsActivated() =>
        File.Exists(LicensePath) &&
        LicenseCode.TryValidateSerial(File.ReadAllText(LicensePath), MachineCode, out _);

    public static bool TryActivate(string serial, out string error)
    {
        if (!LicenseCode.TryValidateSerial(serial, MachineCode, out error))
        {
            return false;
        }

        string directory = Path.GetDirectoryName(LicensePath)
            ?? throw new InvalidOperationException("Could not determine the activation-file directory.");
        Directory.CreateDirectory(directory);
        string temporaryPath = LicensePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        File.WriteAllText(temporaryPath, serial.Trim());
        File.Move(temporaryPath, LicensePath, overwrite: true);
        return true;
    }

    private static string LicensePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MyStore",
        "license.key");

    private static string GetMachineIdentity()
    {
        using RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
        return key?.GetValue("MachineGuid") as string
            ?? throw new InvalidOperationException("Windows could not provide this computer's activation identity.");
    }
}
