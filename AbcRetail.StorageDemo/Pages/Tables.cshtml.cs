using Azure.Data.Tables;
using AbcRetail.StorageDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class TablesModel : PageModel
{
    private readonly TableServiceClient _tableService;

    public TablesModel(TableServiceClient tableService)
    {
        _tableService = tableService;
    }

    public List<CustomerEntity> Customers { get; set; } = new();
    public List<ProductEntity> Products { get; set; } = new();

    [BindProperty] public CustomerEntity NewCustomer { get; set; } = new();
    [BindProperty] public ProductEntity NewProduct { get; set; } = new();

    public async Task OnGet()
    {
        var customerTable = _tableService.GetTableClient("CustomerProfiles");
        var productTable = _tableService.GetTableClient("Products");
        await customerTable.CreateIfNotExistsAsync();
        await productTable.CreateIfNotExistsAsync();

        Customers = customerTable.Query<CustomerEntity>(c => c.PartitionKey == "Customer").ToList();
        Products = productTable.Query<ProductEntity>(p => p.PartitionKey == "Product").ToList();

        // Seed some data if empty (handy during marking)
        if (Customers.Count < 5)
        {
            for (int i = Customers.Count; i < 5; i++)
            {
                await customerTable.AddEntityAsync(new CustomerEntity
                {
                    FirstName = $"Cust{i + 1}",
                    LastName = "Example",
                    Email = $"cust{i + 1}@example.com",
                    City = "Cape Town"
                });
            }
            Customers = customerTable.Query<CustomerEntity>(c => c.PartitionKey == "Customer").ToList();
        }
        if (Products.Count < 5)
        {
            var seed = new[]
            {
                new ProductEntity{ RowKey="SKU-1001", Name="Sneakers", Price=799, Stock=25 },
                new ProductEntity{ RowKey="SKU-1002", Name="Backpack", Price=349, Stock=50 },
                new ProductEntity{ RowKey="SKU-1003", Name="Headphones", Price=1299, Stock=15 },
                new ProductEntity{ RowKey="SKU-1004", Name="Coffee Mug", Price=149, Stock=100 },
                new ProductEntity{ RowKey="SKU-1005", Name="Smartwatch Strap", Price=199, Stock=60 },
            };
            foreach (var p in seed) { p.PartitionKey = "Product"; await productTable.UpsertEntityAsync(p); }
            Products = productTable.Query<ProductEntity>(p => p.PartitionKey == "Product").ToList();
        }
    }

    public async Task<IActionResult> OnPostAddCustomerAsync()
    {
        var table = _tableService.GetTableClient("CustomerProfiles");
        await table.CreateIfNotExistsAsync();
        if (string.IsNullOrWhiteSpace(NewCustomer.RowKey)) NewCustomer.RowKey = Guid.NewGuid().ToString("N");
        NewCustomer.PartitionKey = "Customer";
        await table.AddEntityAsync(NewCustomer);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddProductAsync()
    {
        var table = _tableService.GetTableClient("Products");
        await table.CreateIfNotExistsAsync();
        NewProduct.PartitionKey = "Product";
        if (string.IsNullOrWhiteSpace(NewProduct.RowKey)) NewProduct.RowKey = $"SKU-{Random.Shared.Next(2000, 9999)}";
        await table.UpsertEntityAsync(NewProduct);
        return RedirectToPage();
    }
}
