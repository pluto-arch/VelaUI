using System.Xml;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components;
using Vela.Blazor;

namespace Vela.Docs;

// Only constant parameters on these components can enter the preview tree.
internal static class FragmentPreview
{
    internal sealed record Spec(Type Component, string Example, bool Children, params string[] Attributes);
    internal static readonly Dictionary<string, Spec> Tags = new Spec[]
    {
        new(typeof(VButton), """<VButton Variant="VVariant.Outline" Size="VSize.Medium">保存更改</VButton>""", true, "Variant", "Size", "Disabled", "Loading"),
        new(typeof(VCard), """
            <VCard Class="stack">
                <VBadge Tone="VTone.Success">已连接</VBadge>
                <VAlert Title="工作区已就绪">可以邀请团队成员。</VAlert>
                <VButton Variant="VVariant.Primary">邀请成员</VButton>
            </VCard>
            """, true, "Class"),
        new(typeof(VAlert), """<VAlert Tone="VTone.Success" Title="上传成功">文件已保存。</VAlert>""", true, "Title", "Tone"),
        new(typeof(VBadge), """<VBadge Tone="VTone.Accent">进行中</VBadge>""", true, "Tone"),
        new(typeof(VAvatar), """<VAvatar Name="林夏" Size="VSize.Large" />""", false, "Name", "Size", "Fallback"),
        new(typeof(VProgress), """<VProgress Label="完成进度" Value="68" Max="100" />""", false, "Label", "Value", "Max"),
        new(typeof(VSpinner), """<VSpinner Label="加载中" Size="VSize.Large" />""", false, "Label", "Size"),
        new(typeof(VKbd), """<VKbd>Ctrl + K</VKbd>""", true),
        new(typeof(VBubble), """<VBubble Outgoing="true">你好，Vela</VBubble>""", true, "Outgoing"),
        new(typeof(VMarker), """<VMarker Line="true">今天</VMarker>""", true, "Line"),
        new(typeof(VDisclosure), """<VDisclosure Summary="展开说明" Open="true">可以切换展开状态。</VDisclosure>""", true, "Summary", "Open"),
        new(typeof(VSeparator), """<VSeparator Semantic="true" />""", false, "Semantic", "Vertical"),
        new(typeof(VMessage), """<VMessage Author="Vela" Role="VMessageRole.Assistant">已完成检查。</VMessage>""", true, "Author", "Role", "Time", "Outgoing"),
        new(typeof(VCodeBlock), """<VCodeBlock Text="dotnet build" Language="sh" LineNumbers="true" />""", false, "Text", "Title", "Language", "LineNumbers", "Wrap"),
        new(typeof(VThinking), """<VThinking Title="检索文档" State="VRunState.Completed">找到 3 份示例。</VThinking>""", true, "Title", "State", "Open"),
        new(typeof(VToolCall), """<VToolCall Name="search" Input="VButton" State="VRunState.Completed" Output="找到按钮" Open="true" />""", true, "Name", "State", "Input", "Output", "Error", "Open")
    }.ToDictionary(x => x.Component.Name);

    public static RenderFragment Parse(string text)
    {
        if (text.Length > 6000) throw new FormatException("片段最多 6000 个字符。");
        using var reader = XmlReader.Create(new StringReader("<root>" + text + "</root>"),
            new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var root = XElement.Load(reader);
        if (!root.HasElements) throw new FormatException("请添加一个支持的组件。");
        if (root.Descendants().Take(65).Count() > 64) throw new FormatException("片段最多包含 64 个组件。");
        return Children(root, 0);
    }

    private static RenderFragment Children(XElement parent, int depth)
    {
        if (depth > 8) throw new FormatException("最多嵌套 8 层。");
        var nodes = new List<RenderFragment>();
        foreach (var node in parent.Nodes())
        {
            if (node is XText text && depth > 0 && !text.Value.Contains('@'))
            {
                nodes.Add(b => b.AddContent(0, text.Value));
                continue;
            }
            if (node is not XElement element || !Tags.TryGetValue(element.Name.ToString(), out var spec))
                throw new FormatException("仅支持列出的 Vela 标签及纯文本，不能包含 HTML 或 C# 表达式。");
            if (depth > 0 && parent.Name.LocalName is not ("VCard" or "VMessage" or "VDisclosure" or "VThinking"))
                throw new FormatException($"{parent.Name} 在编辑器中仅支持纯文本内容。");
            if (!spec.Children && !element.IsEmpty && element.Nodes().Any())
                throw new FormatException($"{element.Name} 不支持子内容。");

            var values = new Dictionary<string, object>();
            foreach (var attr in element.Attributes())
            {
                var name = attr.Name.ToString();
                if (!spec.Attributes.Contains(name) || attr.Value.Contains('@'))
                    throw new FormatException($"{element.Name} 不支持该参数或表达式。可用参数为 {string.Join("、", spec.Attributes)}。");
                var type = spec.Component.GetProperty(name)!.PropertyType;
                values[name] = ConvertValue(name, attr.Value, Nullable.GetUnderlyingType(type) ?? type);
            }
            foreach (var attr in spec.Attributes)
            {
                if (spec.Component.GetProperty(attr)!.IsDefined(typeof(EditorRequiredAttribute), true) && !values.ContainsKey(attr))
                    throw new FormatException($"{element.Name} 需要 {attr} 参数。");
            }
            var child = spec.Children ? Children(element, depth + 1) : null;
            nodes.Add(builder =>
            {
                builder.OpenComponent(0, spec.Component);
                foreach (var pair in values) builder.AddComponentParameter(1, pair.Key, pair.Value);
                if (child is not null) builder.AddComponentParameter(2, "ChildContent", child);
                builder.CloseComponent();
            });
        }
        return b => { foreach (var node in nodes) b.AddContent(0, node); };
    }

    private static object ConvertValue(string key, string value, Type type)
    {
        if (key == "Class" && value is not ("stack" or "wrap")) throw new FormatException("Class 仅支持 stack 或 wrap。");
        if (type == typeof(string)) return value;
        if (type == typeof(bool) && bool.TryParse(value, out var flag)) return flag;
        if (type == typeof(int) && int.TryParse(value, out var number)) return number;
        if (type.IsEnum)
        {
            var prefix = type.Name + ".";
            if (value.StartsWith(prefix, StringComparison.Ordinal) && Enum.IsDefined(type, value[prefix.Length..]))
                return Enum.Parse(type, value[prefix.Length..]);
            throw new FormatException($"{key} 可用值为 {string.Join("、", Enum.GetNames(type).Select(n => prefix + n))}。");
        }
        throw new FormatException($"{key} 需要{(type == typeof(bool) ? " true 或 false" : "整数")}。");
    }
}
