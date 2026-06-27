using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Get connection string from either ConnectionStrings:Storage or StorageConnectionString.
// Defaults to "UseDevelopmentStorage=true" in appsettings.json, which points at the
// Azurite local emulator (run "azurite" via npm/Docker before "dotnet run").
// Override with a real Azure Storage connection string via ConnectionStrings__Storage
// (environment variable) or user-secrets when deploying — never commit a real key.
var storageConnStr = builder.Configuration.GetConnectionString("Storage")
                      ?? builder.Configuration["StorageConnectionString"]
                      ?? throw new InvalidOperationException("Storage connection string not configured.");

builder.Services.AddSingleton(new TableServiceClient(storageConnStr));
builder.Services.AddSingleton(new BlobServiceClient(storageConnStr));
builder.Services.AddSingleton(new QueueServiceClient(storageConnStr));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages(); // Razor Pages endpoints

app.Run();
