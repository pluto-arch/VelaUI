using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Consumer;
using Vela.Blazor;

using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
var html = await renderer.Dispatcher.InvokeAsync(async () =>
    (await renderer.RenderComponentAsync<Sample>()).ToHtmlString());

foreach (var fragment in new[] {
    "v-navigation-progress",
    "v-conversation", "Weekly report", "v-model", "Drafts", "v-suggestion", "Summarize",
    "v-artifact", "&lt;script&gt;untrusted()", "v-upload", "Add file", "v-agent-steps", "Prepare download",
    "v-chat", "v-thinking", "read_docs", "Read failed", "data-role=\"Assistant\"",
    "v-prompt", "Write a message", "v-stream", "Live reply", "v-sources", "https://example.org/docs",
    "v-markdown", "<h3>Summary</h3>", "<strong>Hello</strong>", "&lt;script&gt;", "data-language=\"cs\"", "if (a &lt; b)",
    "v-shell", "Vela Studio", "Logs", "Application content",
    "v-form", "Vela package", "data-window=\"true\"", "data-part=\"resize\"", "data-freeze=\"true\"",
    "v-grid", "<caption>Packages</caption>", "v-tree", "aria-level=\"2\"", "Guide.md",
    "v-virtual", "Window-11", "Window-12", "v-range", "id=\"range\"", "2028-02-28", "2028-03-01",
    "v-textarea", "notes-hint", "value=\"2028-02-29\"", "value=\"001234\"", "type=\"radio\"",
    "v-calendar", "value=\"100\"", "v-accordion", "v-chart", "v-transcript", "v-questionnaire",
    "v-card", "v-badge", "v-alert", "type=\"button\"", "type=\"submit\"",
    "aria-busy=\"true\"", "disabled", "id=\"project\"", "for=\"project\"",
    "aria-describedby=\"project-hint project-error\"", "aria-invalid=\"true\"",
    "v-checkbox", "<details", "Native details", "role=\"tablist\"", "aria-selected=\"true\"", "role=\"tabpanel\"",
    "v-popover", "role=\"tooltip\"", "role=\"menuitem\"", "role=\"combobox\"", "value=\"Shanghai\"",
    "v-toasts", "<caption>Results</caption>", "No results", "2147483647", "0 / 0",
    "data-test=\"native\"", "v-input custom", "v-select", "role=\"switch\"", "checked"
})
    if (!html.Contains(fragment)) throw new Exception($"Missing {fragment} in {html}");

foreach (var unsafeText in new[] { "<script>", "javascript:", "data:text/html", "user:secret", "example.org/tracker" })
    if (html.Contains(unsafeText)) throw new Exception($"Unexpected AI markup or URL: {unsafeText}");

if (html.Contains("Window-13")) throw new Exception("Static list rendered beyond its initial window.");
var range = new VDateRange(new(2028, 3, 1), new(2028, 2, 28));
if (range.Days != 3 || !range.Contains(new(2028, 2, 29)) || range.Contains(new(2028, 3, 2)))
    throw new Exception("Invalid inclusive range.");

Console.WriteLine($"Packaged components rendered on {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
