My Store - recovered source code (decompiled from SupermarketPos (3).exe, build of 2026-12-18)

How to open:
1. Install Visual Studio 2022 (Community, free) with the ".NET desktop development" workload and the .NET 8 SDK.
2. Open SupermarketPos.sln, let NuGet restore the packages, then Build.

Notes:
- Code was recovered by decompiling, so original comments and some original variable names are gone.
- The solution builds with Windows targeting enabled. It has not yet been run on Windows or tested with a physical receipt printer.
- The CommunityToolkit source generator is disabled for this recovered source because its generated members are already present in the decompiled files.
- Product and cashier barcode fields work with keyboard-emulating scanners. The product editor focuses and selects the barcode field when opened.
- Receipts are generated as 80 mm PDFs and include the store name and address configured in Settings. The print command uses the Windows default PDF/printer handler.
- The WPF display name and executable assembly name are now `My Store`. Existing data remains under `%LOCALAPPDATA%\SupermarketPos` to preserve current databases.
- LAN mode adds `LanHost/SupermarketPos.LanHost.csproj`; the host alone owns the SQLite database. WPF registers read catalog and submit sales over HTTP.
- Start the host with `POS_HOST_TOKEN` set to a random secret of at least 32 characters. Optional `POS_HOST_URLS` defaults to `http://0.0.0.0:5180`; optional `POS_DB_PATH` selects the host database file.
- Start a WPF client with `POS_HOST_URL` set to the host PC's LAN URL (for example `http://192.168.1.20:5180`) and the same `POS_HOST_TOKEN`. If these values are absent, the WPF app uses its existing local-only mode.
- On the host and the designated standby register only, set a separate random `POS_BACKUP_TOKEN` (at least 32 characters). Only that register downloads SQLite Online Backup snapshots over the authenticated HTTP endpoint, immediately at startup and every two minutes.
- In Settings on the standby, “Promote this PC to host” requires confirmation that the old host is powered off; it starts the packaged host against a copy of the latest snapshot. Update `POS_HOST_URL` on the other registers to the new host address.
- The promotion button expects `LanHost\SupermarketPos.LanHost.exe` beside the app, or an explicit `POS_LAN_HOST_EXECUTABLE` path. Include the host executable and its published runtime files when packaging Windows builds.
- Keep LAN HTTP traffic on a trusted private network; do not expose port 5180 to the public internet. The shared token is sent in an HTTP header.
- Checkout uses a client GUID, an idempotency index, a single SQLite transaction, and a conditional SQL stock update. WAL, `synchronous=FULL`, and a 30-second busy timeout are configured for SQLite.
- Four-station offline licensing: the first launch of each WPF register (including the host PC) shows a machine code. Run `dotnet run --project Tools/MyStore.LicenseIssuer.csproj` on the owner's computer and enter the private signing-key PEM path, a persistent registry JSON path, and the customer's machine code. Each serial is bound to one Windows MachineGuid; one issuer registry accepts at most four distinct computers. This is an offline activation limit, not a server-side entitlement check for custom clients calling the LAN API directly. Do not distribute the private PEM or issuer registry with customer builds. The PEM is not in this source tree.
- Keep LAN HTTP traffic on a trusted private network; do not expose port 5180 to the public internet. The shared token is sent in an HTTP header.
- Automated transaction tests: run `dotnet run --project Tests/MyStore.Tests.csproj`. They cover a concurrent last-item sale, same-GUID retry, process termination during an open transaction, and machine-bound signed serial validation.
- Offline serial licensing deters casual copying but cannot make a locally controlled Windows executable impossible to reverse engineer. The license issuer's four-computer record must be kept private and backed up by the product owner.
- The source/API has not yet been run as a WPF client on Windows; physical receipt-printer and promoted-host workflows remain unverified.

Windows packaging:
- On a Windows PC with the .NET 8 SDK and Visual Studio 2022, run `powershell -ExecutionPolicy Bypass -File publish-windows.ps1`.
- The generated `MyStore-Windows-x64\App\MyStore.exe` is self-contained and should not require a separate .NET 8 installation.
- The LAN host is published inside `MyStore-Windows-x64\App\LanHost`.
- The activation code is saved to `%LOCALAPPDATA%\MyStore\license.key`; valid activation is not requested again until the key is removed or the Windows MachineGuid changes.
