using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// Originally backed by Azure Files Share. Azurite (the local Azure Storage
// emulator) does not support the Files service, so this page uses the
// local filesystem instead — it serves the same purpose (store/list "contract"
// files) without needing any cloud or emulator dependency.
public class FilesModel : PageModel
{
    private readonly string _contractsPath;

    public FilesModel(IWebHostEnvironment env)
    {
        _contractsPath = Path.Combine(env.ContentRootPath, "App_Data", "contracts");
        Directory.CreateDirectory(_contractsPath);
    }

    [BindProperty] public IFormFile? Upload { get; set; }
    public List<string> Files { get; set; } = new();

    public void OnGet()
    {
        Files = Directory.GetFiles(_contractsPath)
            .Select(Path.GetFileName)
            .Where(name => name != null)
            .Select(name => name!)
            .OrderBy(name => name)
            .ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Upload != null && Upload.Length > 0)
        {
            var safeFileName = Path.GetFileName(Upload.FileName);
            var destPath = Path.Combine(_contractsPath, safeFileName);
            await using var fileStream = new FileStream(destPath, FileMode.Create);
            await Upload.CopyToAsync(fileStream);
        }
        return RedirectToPage();
    }
}
