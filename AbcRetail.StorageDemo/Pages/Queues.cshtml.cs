using Azure.Storage.Queues;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

public class QueuesModel : PageModel
{
    private readonly QueueServiceClient _queueService;
    public QueuesModel(QueueServiceClient queueService) { _queueService = queueService; }

    [BindProperty] public string Sku { get; set; } = "SKU-1001";
    [BindProperty] public string ImageName { get; set; } = "sample.jpg";

    public List<string> Peeked { get; set; } = new();

    public async Task OnGet()
    {
        var queue = _queueService.GetQueueClient("orders");
        await queue.CreateIfNotExistsAsync();
        var msgs = await queue.PeekMessagesAsync(maxMessages: 10);
        foreach (var m in msgs.Value) Peeked.Add(m.MessageText);
    }

    public async Task<IActionResult> OnPostEnqueueAsync()
    {
        var queue = _queueService.GetQueueClient("orders");
        await queue.CreateIfNotExistsAsync();
        var payload = JsonSerializer.Serialize(new
        {
            action = "ProcessOrder",
            sku = Sku,
            imageName = ImageName,
            qty = 1,
            whenUtc = DateTime.UtcNow
        });
        await queue.SendMessageAsync(payload);
        return RedirectToPage();
    }
}
