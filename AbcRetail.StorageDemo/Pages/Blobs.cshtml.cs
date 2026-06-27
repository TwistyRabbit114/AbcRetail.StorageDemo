using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class BlobsModel : PageModel
{
    private readonly BlobServiceClient _blobService;
    public BlobsModel(BlobServiceClient blobService) { _blobService = blobService; }

    [BindProperty] public IFormFile? Upload { get; set; }
    public List<Uri> ImageUris { get; set; } = new();

    public async Task OnGet()
    {
        var container = _blobService.GetBlobContainerClient("product-images");
        await container.CreateIfNotExistsAsync(PublicAccessType.Blob);
        await foreach (var item in container.GetBlobsAsync())
        {
            ImageUris.Add(container.GetBlobClient(item.Name).Uri);
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var container = _blobService.GetBlobContainerClient("product-images");
        await container.CreateIfNotExistsAsync(PublicAccessType.Blob);
        if (Upload != null && Upload.Length > 0)
        {
            var blob = container.GetBlobClient(Upload.FileName);
            await using var stream = Upload.OpenReadStream();
            await blob.UploadAsync(stream, overwrite: true);
        }
        return RedirectToPage();
    }
}
