using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Components;
using Vela.Blazor;
using Vela.Docs.Components;

namespace Vela.Docs;

internal static class GuideExport
{
    public static void WriteBlocks(string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var block in Library.Templates)
        {
            var md = new StringBuilder();
            md.AppendLine("<!-- Generated from Library.Blocks.cs and Blocks. -->");
            md.AppendLine($"# {block.Title} · {block.Key}").AppendLine();
            md.AppendLine(block.Intro).AppendLine();
            md.AppendLine($"[打开交互预览](http://127.0.0.1:5168/{block.Url}) · [接入 Vela](../../README.md)").AppendLine();
            md.AppendLine("## 操作示例").AppendLine().AppendLine(block.Usage).AppendLine();
            md.AppendLine("## 接入步骤").AppendLine();
            md.AppendLine("1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。");
            md.AppendLine("2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。").AppendLine();
            foreach (var part in block.Files)
                md.AppendLine($"   - [{part.File}](../../samples/Vela.Docs/Blocks/{part.File})");
            md.AppendLine().AppendLine("3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。").AppendLine();
            md.AppendLine("```razor").AppendLine(GuidePage.Imports).AppendLine("```").AppendLine();
            md.AppendLine("4. 在宿主页放置入口组件。").AppendLine();
            md.AppendLine("```razor").AppendLine($"<{block.Component.Name} />").AppendLine("```").AppendLine();
            md.AppendLine("## 数据与回调").AppendLine().AppendLine(block.Integration).AppendLine();
            if (block.Key == "AIWorkspace")
                md.AppendLine("[接入 Microsoft.Extensions.AI](../agent-integration.md)").AppendLine();
            md.AppendLine($"## {block.File}").AppendLine().AppendLine("```razor").AppendLine(block.Source.TrimEnd()).AppendLine("```");
            File.WriteAllText(Path.Combine(destination, block.Key + ".md"), md.ToString().ReplaceLineEndings("\n"));
        }
        Console.WriteLine($"Exported {Library.Templates.Length} page templates.");
    }

    public static void Write(string destination)
    {
        Directory.CreateDirectory(destination);
        var components = typeof(VButton).Assembly.GetExportedTypes()
            .Where(t => t.Name.StartsWith('V') && !t.IsAbstract && typeof(IComponent).IsAssignableFrom(t))
            .ToDictionary(t => t.Name.Split('`')[0]);
        foreach (var guide in Library.All)
        {
            var component = components[guide.Name];
            var parameters = component.GetProperties().Where(p => p.GetCustomAttribute<ParameterAttribute>() != null);
            foreach (var p in parameters.Where(p => p.Name != "Attributes"))
                if (!guide.Parameters.Any(row => row.Name == p.Name))
                    throw new InvalidOperationException($"Undocumented parameter: {guide.Name}.{p.Name}");
            components.Remove(guide.Name);

            var md = new StringBuilder();
            md.AppendLine("<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->");
            md.AppendLine($"# {guide.Name} · {guide.Title}").AppendLine();
            md.AppendLine(guide.Intro).AppendLine();
            md.AppendLine($"[本地交互预览](http://127.0.0.1:5168/{guide.Url}) · [组件对照表](../shadcn-coverage.md)").AppendLine();
            md.AppendLine("[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。").AppendLine();
            md.AppendLine("```razor").AppendLine(GuidePage.Imports).AppendLine("```");
            foreach (var example in guide.Examples)
            {
                md.AppendLine().AppendLine($"## {example.Title}").AppendLine();
                md.AppendLine($"{example.Hint} [查看 {example.File}](../../samples/Vela.Docs/Blocks/{example.File})").AppendLine();
                md.AppendLine("```razor").AppendLine(example.Source.TrimEnd()).AppendLine("```");
            }
            md.AppendLine().AppendLine("## 参数与事件").AppendLine();
            md.AppendLine("| 参数 | 类型 | 默认值 | 说明 |").AppendLine("| --- | --- | --- | --- |");
            foreach (var p in guide.Parameters)
                md.AppendLine($"| `{p.Name}` | `{p.Type}` | {p.Default} | {p.Description} |");
            md.AppendLine().AppendLine("## 渲染与交互").AppendLine().AppendLine(guide.Rendering).AppendLine().AppendLine(guide.Usage);
            File.WriteAllText(Path.Combine(destination, guide.Name + ".md"), md.ToString().ReplaceLineEndings("\n"));
        }
        if (components.Count > 0)
            throw new InvalidOperationException($"Missing guides: {string.Join(", ", components.Keys)}");
        Console.WriteLine($"Exported {Library.All.Length} guides, {Library.All.Sum(g => g.Examples.Length)} examples.");
    }
}
