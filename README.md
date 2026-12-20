# 🛒 Supermarket POS

A real, object-oriented **point-of-sale** desktop application for a small supermarket — scan products, build a cart, apply discounts, take payment, print a TR-style receipt, and decrement stock — backed by an admin area for products, inventory, sales history and end-of-day reports.

Runs locally on SQLite without internet, or shares checkout and stock over a trusted local network. Ships as a self-contained Windows `.exe` plus a LAN-host package.

> Built with correctness as the headline requirement: **money is `decimal` everywhere**, VAT (KDV) is extracted from KDV-inclusive shelf prices, and all rounding is 2-decimal *away-from-zero*. The pricing/VAT/discount/change logic is unit-tested.

---

## Screenshots

### Dashboard
![Dashboard](docs/dashboard.png)

### Register (POS)
![Register / POS](docs/pos.png)

### Products & Inventory
![Products & Inventory](docs/products.png)

### PDF output

| Shelf labels (barcodes) | Receipt (fiş) |
|---|---|
| ![Shelf labels](docs/shelf-labels.png) | ![Receipt](docs/receipt.png) |

---

## Features

- **Dashboard (Admin)** — colorful live metric cards: today's revenue / sales / VAT collected, plus total products, categories and low-stock count.
- **Register / POS** — barcode scan or name search **plus colorful category tiles for tap-to-browse**, editable cart (pieces & weighed kg items), per-line and whole-cart discounts, live totals + per-rate VAT breakdown, cash (with live change) or simulated card payment, on-screen + PDF receipt, automatic stock decrement.
- **Products & Inventory (Admin)** — CRUD products & categories, set price/VAT/stock, restock, **low-stock highlighting** + status badges, and **printable shelf labels (PDF with EAN-13 barcodes)**.
- **Weight (variable-measure) barcodes** — scale-printed EAN-13 codes (`2`-prefix + PLU + grams) are decoded at the register and added to the cart with the exact weighed quantity. Example: `2000001012505` → 1.250 kg Domates.
- **Sales & Reports (Admin)** — date-filtered sales history, open any receipt, **X-report** (running day totals) and **Z-report** (end-of-day close) with VAT breakdown and cash/card split, export reports to PDF.
- **Settings (Admin)** — store name/address (receipt header), language, low-stock threshold, configurable KDV rate list.
- **i18n** — Turkish (default) + English, switchable at runtime; no hardcoded user-facing strings (all from `.resx`).
- **Auth & roles** — BCrypt-hashed passwords, Cashier vs Admin gating.
- **Offline activation** — signed license codes bound to a computer, with up to four computers registered per license.
- **Shared LAN checkout** — one host owns the authoritative SQLite database; registers load its catalog and submit idempotent sales over HTTP.
- **LAN standby** — an explicitly configured standby register downloads SQLite snapshots every two minutes and can be promoted after the previous host is shut down.
- **Keyboard-first register** — `Enter` adds the scanned item, `F2` cash, `F3` card, `F4` clear cart discount.

---

## Architecture

Clean, layered OOP with dependencies pointing inward. **The domain depends on nothing.**

```
SupermarketPos.Wpf            Presentation — WPF + MVVM (Views/ViewModels), DI composition root
        │
        ▼
SupermarketPos.Application    Use-cases — service interfaces + implementations, DTOs
        │
        ▼
SupermarketPos.Domain         Entities, value objects, enums, domain rules — NO framework deps

SupermarketPos.Infrastructure EF Core DbContext, repositories, migrations, seed, QuestPDF receipts
   (implements Application/Domain abstractions; referenced only by the composition root)
```

**Why these layers?** Business rules (stock invariants, VAT/discount math, change calculation) live in the
framework-free **Domain**, so they are trivially unit-testable and cannot be corrupted by UI or DB concerns.
The **Application** layer expresses use-cases against interfaces (`IProductRepository`, `ISaleService`, …).
**Infrastructure** supplies the concrete EF Core / QuestPDF implementations, and the **WPF** project is just a
thin, bindable shell wired together by dependency injection in `App.xaml.cs`.

Highlights:
- **Polymorphism #1 — Discounts** (`Discount` → `PercentageDiscount`, `FixedAmountDiscount`), a Strategy.
- **Polymorphism #2 — Payments** (`Payment` → `CashPayment`, `CardPayment`).
- **Single source of truth for money** — `PricingService` does every total, VAT extraction and discount distribution.
- Domain invariants enforced inside entities (can't sell more than stock, qty > 0, tendered ≥ total, etc.).

---

## Tech stack

- **C# / .NET 8**, **WPF** + **MVVM** (CommunityToolkit.Mvvm)
- **Entity Framework Core 8** + **SQLite** (migrations + seed)
- **Microsoft.Extensions.DependencyInjection** (composition root)
- **QuestPDF** (receipts & report PDFs)
- **BCrypt.Net** (password hashing)
- **xUnit** + **FluentAssertions** (tests)

---

## Getting started

```bash
# restore + build
dotnet build

# run the test suite (pricing/VAT/discount/change/stock/auth/receipt-no)
dotnet test

# run the app (Windows)
dotnet run --project src/SupermarketPos.Wpf
```

### Default logins
| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `admin` |
| Cashier | `kasa` | `1234` |

> The seeded passwords are for first-run only — change them in a real deployment.

### Where is the database?
A SQLite file is created on first run at:

```
%LOCALAPPDATA%\SupermarketPos\pos.db
```

It is migrated and seeded automatically (11 categories, ~60 products with mixed KDV rates incl. weighed produce/meat, the two accounts, store settings).

---

### Multiple registers on a local network

Extract the complete `MyStore-Windows-x64.zip` package on each register. The host computer runs `LanHost\SupermarketPos.LanHost.exe`; it must remain on and reachable by the other registers. The other computers run `SupermarketPos.exe` as clients. Configure Windows user environment variables before starting each app, then restart it so the variables are loaded.

On the **host**, set `POS_HOST_TOKEN` to a private random value of at least 32 characters. Optionally set `POS_BACKUP_TOKEN` to a different private value for the standby, and set `POS_HOST_URLS` to `http://0.0.0.0:5180` if the default port needs to change. Allow the chosen TCP port through the host computer's firewall for the store's private network only. The host executable uses `%LOCALAPPDATA%\SupermarketPos\pos.db` by default; set `POS_DB_PATH` on the host if a different database path is required.

On each **client**, set `POS_HOST_URL` to the host's LAN address, for example `http://192.168.1.20:5180/`, and set `POS_HOST_TOKEN` to the same value as the host. A standby client additionally sets `POS_BACKUP_TOKEN` to the host's backup token. Its snapshot is saved at `%LOCALAPPDATA%\MyStore\host-backup.db`; the Settings page offers promotion after you confirm the previous host is powered off. Promotion is manual and does not automatically change the other clients' `POS_HOST_URL` values.

This LAN host is intended for a trusted private network, not direct exposure to the internet. This package does not install the host as a Windows service or configure firewall rules automatically.

### Offline license issuing

The activation code is tied to the computer code displayed by the app. Build and run `tools/MyStore.LicenseIssuer` from the source ZIP on a trusted machine, then provide the requested private-key PEM path, private registry JSON path, and computer code. Keep the private key and registry backed up securely; neither belongs in the application package, source ZIP, or public repository. One license registry supports up to four computer activations.

## Publish to a single `.exe`

```bash
dotnet publish src/SupermarketPos.Wpf/SupermarketPos.Wpf.csproj -c Release -r win-x64 ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true
```

Output: `src/SupermarketPos.Wpf/bin/Release/net8.0-windows/win-x64/publish/SupermarketPos.exe`
(a self-contained, ~70 MB single file — no .NET install required on the target machine). Double-click to run.

Startup and unhandled application errors are written to `%LOCALAPPDATA%\MyStore\startup.log`.
The Windows build workflow also publishes the self-contained LAN host into the `LanHost` subfolder and creates `MyStore-Windows-x64.zip` containing both the desktop app and host. The WPF publish settings above are unchanged.

---

## How VAT & pricing work

Turkish retail convention: the shelf/`UnitPrice` is **KDV-inclusive** (gross). To avoid rounding drift,
VAT is **extracted from the inclusive gross, grouped by rate**:

```
gross = Σ line gross (per rate)         // after line discounts
net   = round2(gross / (1 + rate))      // pre-tax base
vat   = round2(gross - net)             // tax portion
```

All money is `decimal`; every rounding is `Math.Round(x, 2, MidpointRounding.AwayFromZero)`.
A **whole-cart discount** is distributed across lines *proportionally to their gross* before VAT extraction,
and the rounding residual is parked on the largest line so the parts always sum exactly to the discounted total.
VAT rates are **not hardcoded** — they live on each product and in Settings (defaults: Turkey's 1% / 10% / 20%).

Example: a `120,00 ₺` item at 20% KDV → net `100,00 ₺`, VAT `20,00 ₺`. Cash tendered `150,00 ₺` → change `30,00 ₺`.

---

## License

[MIT](LICENSE)

---

<p align="center"><sub>Developed by <b>Sm3th</b></sub></p>
