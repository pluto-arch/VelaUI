using System.IO.Compression;
using System.Text;
using Vela.Docs.Components;

namespace Vela.Docs;

internal static class BlockDownload
{
    public static IResult Get(string key)
    {
        var template = Library.Templates.SingleOrDefault(item => item.Key == key);
        if (template is null) return Results.NotFound();

        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            void Add(string path, string text)
            {
                using var writer = new StreamWriter(zip.CreateEntry(path).Open(), new UTF8Encoding(false));
                writer.Write(text);
            }

            foreach (var file in template.Files)
                Add($"VelaBlocks/{file.File}", file.Source);
            Add("VelaBlocks/_Imports.razor", GuidePage.Imports + Environment.NewLine);
            Add("wwwroot/blocks.css", Library.BlockStyles);
            Add("README.md", $"""
                # Vela · {template.Title}

                {template.Intro}

                ## 在现有 Blazor 应用中使用

                1. 引用 Vela.Blazor 0.1.0-preview.9，启用静态资源和交互式渲染。
                2. 将 VelaBlocks 放入项目的组件目录，将 wwwroot/blocks.css 放入应用的 wwwroot。
                3. 在宿主 head 中先引入 _content/Vela.Blazor/vela.css，再引入 blocks.css。
                4. 在调用页引入 VelaBlocks 所在的完整命名空间，放置 `<{template.Component.Name} />`。

                ## 操作

                {template.Usage}

                ## 接入业务

                {string.Join(Environment.NewLine + Environment.NewLine, template.Files.Select(f => f.Integration))}
                """);
        }
        return Results.File(buffer.ToArray(), "application/zip", $"Vela-{template.Key}.zip");
    }
}
