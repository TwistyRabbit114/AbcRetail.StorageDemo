# AbcRetail.StorageDemo

A small ASP.NET Core 8 (Razor Pages) application demonstrating practical, hands-on
use of Azure's core storage primitives — Table, Blob, and Queue storage — through
the official Azure SDKs, wired into a real, runnable web app rather than isolated
snippets.

The project is fully runnable **locally with no Azure subscription**, using the
official Azurite emulator, so anyone cloning this repo can see it working in
under a minute.

## What this project demonstrates

- **Azure SDK integration in .NET** — `Azure.Data.Tables`, `Azure.Storage.Blobs`,
  and `Azure.Storage.Queues`, registered via dependency injection (`Program.cs`)
  and consumed through typed clients in each page model.
- **Table Storage modeling** — `ITableEntity` implementations (`CustomerEntity`,
  `ProductEntity`) with partition/row key design, `Query<T>()` filtering, and
  `UpsertEntityAsync` for idempotent writes.
- **Blob Storage** — container creation, public-access configuration, and file
  upload/listing via `BlobContainerClient` / `BlobClient`.
- **Queue Storage** — message enqueueing and peeking for a simple async
  order-processing flow, including JSON-serialized message payloads.
- **Razor Pages architecture** — page-model (`PageModel`) separation of concerns,
  model binding (`[BindProperty]`), and POST handler conventions
  (`OnPostAddCustomerAsync`, `OnPostEnqueueAsync`, etc.).
- **Configuration & secrets hygiene** — connection strings resolved through
  layered configuration (`appsettings.json` → environment variables →
  user-secrets), with no credentials committed to source control.
- **Local-first engineering judgment** — recognized that Azure Files Share isn't
  supported by the Azurite emulator and substituted a local-disk equivalent for
  that one feature, rather than leaving the whole app dependent on a cloud
  resource it didn't need to be.

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 (Razor Pages) |
| Cloud SDKs | Azure.Data.Tables · Azure.Storage.Blobs · Azure.Storage.Queues |
| Local storage emulation | [Azurite](https://github.com/Azure/Azurite) |
| Frontend | Bootstrap 5, jQuery, jQuery Validation |
| Language | C# / .NET 8 |

## Modules

| Page | Azure service emulated | What it shows |
|---|---|---|
| **Tables** | Table Storage | CRUD against two entity types, auto-seeded demo data |
| **Blobs** | Blob Storage | Image upload to a public blob container, listing blobs back out |
| **Queues** | Queue Storage | Enqueueing structured "process order" messages, peeking the queue |
| **Files** | *(local disk)* | File upload/listing — substituted for Azure Files Share, which Azurite doesn't emulate |

## Running it locally

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
and either [Node.js](https://nodejs.org/) or Visual Studio (which bundles Azurite).

**1. Start Azurite** (the local Azure Storage emulator) in one terminal:

```bash
npx azurite
```
*(Using Visual Studio? You can run its bundled copy instead —
`Common7\IDE\Extensions\Microsoft\Azure Storage Emulator\azurite.exe` inside your
VS install folder.)*

**2. Run the app** in another terminal:

```bash
cd AbcRetail.StorageDemo
dotnet run
```

Open the URL printed in the console and try each module from the home page.

The default connection string in `appsettings.json` is already set to
`UseDevelopmentStorage=true` — the standard shortcut that points the Azure SDKs
at Azurite, so no further configuration is needed.

### Pointing at a real Azure Storage account instead

```bash
dotnet user-secrets set "ConnectionStrings:Storage" "<your real connection string>"
```
Never put a real connection string in `appsettings.json` — it gets committed to
git.

## Project structure

```
AbcRetail.StorageDemo/
├── Models/              # ITableEntity implementations
├── Pages/               # Razor Pages + page models (one per storage service)
├── Program.cs           # DI registration, configuration, middleware pipeline
├── appsettings.json      # Connection string config (Azurite by default)
└── wwwroot/              # Bootstrap/jQuery static assets
```

## Notes

- Table data is seeded automatically on first load if the tables are empty —
  handy for demoing without manual setup.
- Uploaded contract files are written to `App_Data/contracts/` (git-ignored).
- This started as a coursework project exploring Azure Storage and was since
  cleaned up for portfolio use: removed unused dependencies, fixed a connection
  string mismatch, and made it runnable entirely offline.
