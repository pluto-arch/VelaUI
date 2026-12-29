using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vela.Blazor;

using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
var rows = Enumerable.Range(1, 10_000).ToArray();
VGridColumn<int>[] columns = [
    new("id", "Build", id => id), new("queue", "Queue", id => id % 4),
    new("ms", "Duration", id => id % 100 + 5)
];
var results = new List<object>();
foreach (var (mode, pageSize, height, expected) in new[] {
    ("paged", 25, (int?)null, 25), ("virtual", 25, (int?)288, 6), ("all", rows.Length, (int?)null, rows.Length)
})
{
    var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> {
        ["Caption"] = "Builds", ["Items"] = rows, ["Columns"] = columns,
        ["RowKey"] = (Func<int,string>)(i => i.ToString()), ["PageSize"] = pageSize,
        ["VirtualHeight"] = height, ["RowHeight"] = 48
    });
    var times = new List<double>();
    var allocations = new List<long>();
    var bytes = 0;
    for (var i = -3; i < 11; i++)
    {
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var before = GC.GetTotalAllocatedBytes(true);
        var start = Stopwatch.GetTimestamp();
        var html = await renderer.Dispatcher.InvokeAsync(async () =>
            (await renderer.RenderComponentAsync<VDataGrid<int>>(parameters)).ToHtmlString());
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        var allocated = GC.GetTotalAllocatedBytes(true) - before;
        if (html.Split("data-part=\"row\"").Length - 1 != expected)
            throw new InvalidOperationException($"Unexpected {mode} row count");
        if (i < 0) continue;
        times.Add(elapsed);
        allocations.Add(allocated);
        bytes = Encoding.UTF8.GetByteCount(html);
    }
    results.Add(new { mode, renderedRows = expected, htmlBytes = bytes,
        medianMilliseconds = Math.Round(times.Order().ElementAt(times.Count / 2), 3),
        medianAllocatedBytes = allocations.Order().ElementAt(allocations.Count / 2) });
}

var sizes = new List<object>();
if (args.Length > 0)
{
    var files = new DirectoryInfo(args[0]).GetFiles("*.wasm");
    if (files.Length == 0) throw new InvalidOperationException("No published WebAssembly files");
    foreach (var group in new[] { "all", "Vela.Blazor" })
    {
        var selected = files.Where(f => group == "all" || f.Name.StartsWith(group + ".", StringComparison.Ordinal)).ToArray();
        if (selected.Length == 0) throw new InvalidOperationException($"Missing {group}");
        var compressed = selected.Select(f => new FileInfo(f.FullName + ".br")).ToArray();
        sizes.Add(new { group, files = selected.Length, bytes = selected.Sum(f => f.Length),
            brotliBytes = compressed.All(f => f.Exists) ? compressed.Sum(f => f.Length) : (long?)null });
    }
}
Console.WriteLine(JsonSerializer.Serialize(new {
    runtime = RuntimeInformation.FrameworkDescription, architecture = RuntimeInformation.ProcessArchitecture.ToString(),
    rows = rows.Length, warmup = 3, iterations = 11, ssr = results, wasm = sizes
}, new JsonSerializerOptions { WriteIndented = true }));
