using System.IO.Compression;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Components;
using Vela.Blazor;
using Vela.Docs.Components;

namespace Vela.Docs;

internal static class GuideExport
{
    public static byte[] AdminArchive()
    {
        const string prefix = "AdminBundle/";
        var assembly = typeof(GuideExport).Assembly;
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var name in assembly.GetManifestResourceNames().Order(StringComparer.Ordinal))
            {
                if (!name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                using var source = assembly.GetManifestResourceStream(name)!;
                using var target = zip.CreateEntry(name[prefix.Length..].Replace('\\', '/')).Open();
                source.CopyTo(target);
            }
        }
        return buffer.ToArray();
    }

    public static void WriteBlocks(string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var block in Library.Templates)
        {
            var md = new StringBuilder();
            md.AppendLine("<!-- Generated from Library.Blocks.cs and Blocks. -->");
            md.AppendLine($"# {block.Title} · {block.Key}").AppendLine();
            md.AppendLine(block.Intro).AppendLine();
            md.AppendLine($"[打开交互预览](https://velaui.dotnetgeek.club/{block.Url}) · [接入 Vela](../../README.md)").AppendLine();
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
        DocsLanguage.Validate();
        ValidateReleases();
        Directory.CreateDirectory(destination);
        ValidateContracts();
        foreach (var guide in Library.All)
        {
            var md = new StringBuilder();
            md.AppendLine("<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->");
            md.AppendLine($"# {guide.Name} · {guide.Title}").AppendLine();
            md.AppendLine(guide.Intro).AppendLine();
            var previewLink = guide.Name == "VNavigationProgress"
                ? "[后台路由示例](../../samples/Vela.Admin/Components/Routes.razor)"
                : $"[打开交互预览](https://velaui.dotnetgeek.club/{guide.Url})";
            md.AppendLine($"{previewLink} · [Vela 组件索引](../component-index.md)").AppendLine();
            md.AppendLine("[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。").AppendLine();
            md.AppendLine("```razor").AppendLine(GuidePage.Imports).AppendLine("```");
            if (guide.Name == "VNavigationProgress")
            {
                md.AppendLine().AppendLine("在 `Routes.razor` 的 `Router` 前放置一个实例。仅跟踪路由无需注册服务。见[导航接入指南](../navigation.md#导航进度条)。").AppendLine();
                md.AppendLine("```razor").AppendLine(GuidePage.ProgressSetup).AppendLine("```");
                md.AppendLine().AppendLine("手动任务还需在 `Program.cs` 注册服务。").AppendLine();
                md.AppendLine("```csharp").AppendLine(GuidePage.ProgressRegistration).AppendLine("```");
            }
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
        Console.WriteLine($"Exported {Library.All.Length} guides, {Library.All.Sum(g => g.Examples.Length)} examples.");
    }

    private static void ValidateReleases()
    {
        const string source = "samples/Vela.Docs/Library.Releases.cs";
        var releases = Library.Releases;
        if (releases.Length == 0 || releases[0].Version != Library.Version || !releases[0].Listed)
            throw new InvalidOperationException($"Add bilingual notes for both packages at version {Library.Version} to the top of {source}.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var previous = DateOnly.MaxValue;
        foreach (var release in releases)
        {
            if (release.Date == default || release.Date > previous || !seen.Add(release.Version) ||
                !System.Text.RegularExpressions.Regex.IsMatch(release.Version, @"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$"))
                throw new InvalidOperationException($"Check the version, date and newest-first order for {release.Version} in {source}.");
            previous = release.Date;
            foreach (var text in new[] { release.Zh, release.En })
                if (string.IsNullOrWhiteSpace(text.Title) || string.IsNullOrWhiteSpace(text.Components) || string.IsNullOrWhiteSpace(text.Templates))
                    throw new InvalidOperationException($"Missing title, component or template notes for {release.Version} in {source}.");
        }
    }

    internal static void ValidateContracts()
    {
        var components = typeof(VButton).Assembly.GetExportedTypes()
            .Where(t => t.Name.StartsWith('V') && !t.IsAbstract && typeof(IComponent).IsAssignableFrom(t))
            .ToDictionary(t => t.Name.Split('`')[0]);
        var problems = new List<string>();
        var nullability = new NullabilityInfoContext();
        foreach (var guide in Library.All)
        {
            if (!components.Remove(guide.Name, out var component))
            {
                problems.Add($"Unknown or duplicate component: {guide.Name}");
                continue;
            }
            var rows = guide.Parameters.ToDictionary(p => p.Name);
            var defaults = component.ContainsGenericParameters ? null : Activator.CreateInstance(component);
            foreach (var property in component.GetProperties())
            {
                if (property.GetCustomAttribute<ParameterAttribute>() is not { } attribute) continue;
                if (attribute.CaptureUnmatchedValues && property.Name == "Attributes") continue;
                var id = $"{guide.Name}.{property.Name}";
                if (!rows.Remove(property.Name, out var row))
                {
                    problems.Add($"Undocumented: {id}");
                    continue;
                }
                if (attribute.CaptureUnmatchedValues) continue;
                var type = property.PropertyType;
                var expected = TypeName(nullability.Create(property));
                if (expected != row.Type.Replace(" ", ""))
                    problems.Add($"{id}: expected {expected}, documented {row.Type}");
                if (defaults is not null && (type.IsEnum || type == typeof(bool) || type == typeof(int)) &&
                    row.Default != "必填" && !string.Equals(property.GetValue(defaults)?.ToString(), row.Default, StringComparison.OrdinalIgnoreCase))
                    problems.Add($"{id}: default {property.GetValue(defaults)}, documented {row.Default}");
            }
            foreach (var row in rows.Values)
                if (row.Type != "HTML 属性" && !(row.Type == "泛型参数" && component.GetGenericArguments().Any(t => t.Name == row.Name)))
                    problems.Add($"Unknown parameter: {guide.Name}.{row.Name}");
        }
        problems.AddRange(components.Keys.Select(k => $"Missing guide: {k}"));
        if (problems.Count > 0) throw new InvalidOperationException(string.Join(Environment.NewLine, problems));
    }

    private static string TypeName(NullabilityInfo info)
    {
        var type = info.Type;
        var suffix = !type.IsValueType && !type.IsGenericParameter && info.ReadState == NullabilityState.Nullable ? "?" : "";
        if (info.ElementType is not null) return TypeName(info.ElementType) + "[]" + suffix;
        if (Nullable.GetUnderlyingType(type) is { } value) return Alias(value) + "?";
        if (type.IsGenericType)
            return type.Name.Split('`')[0] + "<" + string.Join(",", info.GenericTypeArguments.Select(TypeName)) + ">" + suffix;
        return Alias(type) + suffix;
    }

    private static string Alias(Type type) => type.Name switch
    {
        "String" => "string", "Boolean" => "bool", "Int32" => "int", "Int64" => "long",
        "Double" => "double", "Single" => "float", "Decimal" => "decimal", "Object" => "object",
        _ => type.Name
    };
}
