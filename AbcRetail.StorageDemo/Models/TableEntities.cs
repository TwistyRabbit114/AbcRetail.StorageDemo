using Azure;
using Azure.Data.Tables;

namespace AbcRetail.StorageDemo.Models
{
    public class CustomerEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; } = Guid.NewGuid().ToString("N");
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string City { get; set; } = "";
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }

    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Product";
        public string RowKey { get; set; } = ""; // Use SKU as RowKey, e.g. "SKU-1001"
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageBlobName { get; set; } = ""; // filename in Blob Storage
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
