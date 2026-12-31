using System.IO.Compression;
using System.Text;
using Vela.Docs.Components;

namespace Vela.Docs;

internal static class BlockDownload
{
    private static readonly Lazy<byte[]> Admin = new(AdminArchive);

    public static byte[] AdminArchive()
    {
        const string prefix = "AdminBundle/";
        var assembly = typeof(BlockDownload).Assembly;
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

    public static IResult Get(string key)
    {
        if (key == "VelaAdmin") return Results.File(Admin.Value, "application/zip", "Vela.Admin.zip");
        var template = DocsLanguage.Templates.SingleOrDefault(item => item.Key == key);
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
            using var license = new StreamReader(typeof(BlockDownload).Assembly.GetManifestResourceStream("AdminBundle/LICENSE")!);
            Add("VELA-LICENSE.txt", license.ReadToEnd());
            Add("README.md", DocsLanguage.IsEnglish ? $"""
                # Vela · {template.Title}

                {template.Intro}

                ## Use in a Blazor app

                [Documentation](https://velaui.dotnetgeek.club/blocks) · [Source](https://github.com/pluto-arch/VelaUI) · [MIT license](VELA-LICENSE.txt)

                1. Reference Vela.Blazor {Library.Version} and enable static assets and interactive rendering.
                2. Copy VelaBlocks to your components folder and wwwroot/blocks.css to your app's wwwroot.
                3. Load _content/Vela.Blazor/vela.css followed by blocks.css in the page head.
                4. Import the full namespace of VelaBlocks on the page and add `<{template.Component.Name} />`.

                ## Try it

                {template.Usage}

                ## Integration

                {string.Join(Environment.NewLine + Environment.NewLine, template.Files.Select(f => f.Integration))}
                """ : $"""
                # Vela · {template.Title}

                {template.Intro}

                ## 在现有 Blazor 应用中使用

                [官方文档](https://velaui.dotnetgeek.club/blocks) · [源码](https://github.com/pluto-arch/VelaUI) · [MIT 许可](VELA-LICENSE.txt)

                1. 引用 Vela.Blazor {Library.Version}，启用静态资源和交互式渲染。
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
