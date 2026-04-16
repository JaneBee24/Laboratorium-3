using OrderFlow.Models;
using OrderFlow.Persistence;
using OrderFlow.Services;
using OrderFlow.Watchers;
using System.Text.Json;

var repo = new OrderRepository();

var orders = new List<Order>
{
    new Order { Id = 1, TotalAmount = 1000, Status = "New", CustomerId = 1 },
    new Order { Id = 2, TotalAmount = 2000, Status = "Completed", CustomerId = 2 }
};

await repo.SaveToJsonAsync(orders, "data/orders.json");
await repo.SaveToXmlAsync(orders, "data/orders.xml");

var fromJson = await repo.LoadFromJsonAsync("data/orders.json");
var fromXml = await repo.LoadFromXmlAsync("data/orders.xml");

Console.WriteLine($"JSON count: {fromJson.Count}");
Console.WriteLine($"XML count: {fromXml.Count}");
Console.WriteLine($"JSON sum: {fromJson.Sum(o => o.TotalAmount)}");
Console.WriteLine($"XML sum: {fromXml.Sum(o => o.TotalAmount)}");

var builder = new XmlReportBuilder();

var report = builder.BuildReport(fromJson);

await builder.SaveReportAsync(report, "data/report.xml");

var high = await builder.FindHighValueOrderIdsAsync("data/report.xml", 1000m);

Console.WriteLine("High value orders:");
foreach (var id in high)
{
    Console.WriteLine(id);
}

// ---------------- WATCHER PART ----------------

var pipeline = new OrderPipeline();

pipeline.StatusChanged += o =>
{
    Console.WriteLine($"Status changed: {o.Id} -> {o.Status}");
};

Directory.CreateDirectory("inbox");

var watcher = new InboxWatcher("inbox", pipeline);

Console.WriteLine("Watcher started...");

// auto test generator
_ = Task.Run(async () =>
{
    int i = 1;

    while (true)
    {
        var batch = new List<Order>
        {
            new Order { Id = i, TotalAmount = 1200, Status = "New", CustomerId = 1 },
            new Order { Id = i + 1, TotalAmount = 400, Status = "New", CustomerId = 2 }
        };

        var json = JsonSerializer.Serialize(batch, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        var path = Path.Combine("inbox", $"orders_{i}.json");
        await File.WriteAllTextAsync(path, json);

        Console.WriteLine($"Created file: {path}");

        i += 2;
        await Task.Delay(4000);
    }
});

await Task.Delay(-1);