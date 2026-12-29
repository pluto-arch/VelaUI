using System.Globalization;
using System.Text.Json;

namespace Vela.Docs;

internal static class DocsLanguage
{
    internal static bool IsEnglish => CultureInfo.CurrentUICulture.Name == "en-US";
    internal static string L(string chinese, string english) => IsEnglish ? english : chinese;
    internal static string BlockSource(Type type) => Library.Resource($"{type.Namespace!.Split('.').Last()}.{type.Name}.razor");

    // Keep the layout snippet usable outside the docs site.
    internal static string LayoutSource => System.Text.RegularExpressions.Regex.Replace(
        Library.Resource("Workspace.WorkspaceLayout.razor").Replace("<LanguageSwitch />", ""),
        """(@?)L\("([^"]*)", "([^"]*)"\)""", m =>
        {
            var label = L(m.Groups[2].Value, m.Groups[3].Value);
            return m.Groups[1].Length == 0 ? $"\"{label}\"" : label;
        });

    internal static PageBlock[] TemplatesFor(Type component) =>
        component.Namespace == typeof(Blocks.WorkspaceApp).Namespace ? Library.Templates : English.Templates;

    // Keep the source catalog independent of request culture for Markdown export.
    private static class English
    {
        private static readonly Dictionary<string, string> Text =
            JsonSerializer.Deserialize<Dictionary<string, string>>(Library.Resource("Localization.Guides.en.json"))!;

        internal static string Translate(string text)
        {
            if (Text.TryGetValue(text, out var value)) return value;
            if (text.Any(c => c is >= '一' and <= '鿿'))
                throw new InvalidOperationException($"Missing English documentation: {text}");
            return text;
        }

        private static Type ExampleType(Type type) =>
            typeof(Library).Assembly.GetType($"Vela.Docs.EnglishBlocks.{type.Name}", throwOnError: true)!;

        private static Demo Example(Demo demo) => new(Translate(demo.Title), ExampleType(demo.Type),
            Translate(demo.Hint), Translate(demo.Category));

        internal static readonly Guide[] Guides = Library.All.Select(guide => new Guide(
            guide.Name, Translate(guide.Title), Translate(guide.Group), Translate(guide.Intro),
            Translate(guide.Rendering), Translate(guide.Usage),
            guide.Parameters.Select(p => new Property(p.Name, Translate(p.Type), Translate(p.Default), Translate(p.Description))).ToArray(),
            guide.Examples.Select(Example).ToArray())).ToArray();

        internal static readonly Demo[][] Columns = Library.Columns.Select(c => c.Select(Example).ToArray()).ToArray();
        internal static readonly PageBlock[] Templates = Library.Templates.Select(t => new PageBlock(
            t.Key, Translate(t.Title), ExampleType(t.Component), Translate(t.Intro), Translate(t.Usage), Translate(t.Integration))).ToArray();
    }

    internal static string SearchAliases(Guide guide) => $"{guide.Aliases} {English.Translate(guide.Aliases)}";

    // Run with the existing API export checks so untranslated metadata is caught before publication.
    internal static void Validate()
    {
        foreach (var guide in English.Guides) _ = SearchAliases(guide);
        foreach (var template in English.Templates) _ = template.Source;
    }

    internal static Guide[] Guides => IsEnglish ? English.Guides : Library.All;
    internal static Demo[][] Columns => IsEnglish ? English.Columns : Library.Columns;
    internal static PageBlock[] Templates => IsEnglish ? English.Templates : Library.Templates;
    internal static Guide[] OtherGuides => IsEnglish ? Library.All : English.Guides;
    internal static PageBlock[] OtherTemplates => IsEnglish ? Library.Templates : English.Templates;
}
