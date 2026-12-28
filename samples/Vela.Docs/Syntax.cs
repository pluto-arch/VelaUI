using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace Vela.Docs;

internal static class Syntax
{
    private static readonly Regex Tokens = new(
        """(?<str>"(?:\\.|[^"\\\r\n])*"|'[^'\r\n]*'|#[a-fA-F0-9]{3,8}\b)|(?<comment>//[^\n]*|@\*[\s\S]*?\*@|<!--[\s\S]*?-->)|(?<tag></?[A-Za-z][\w.]*|--vela-[\w-]+)|(?<key>@[\w-]+|\b(?:dotnet|using|new|return|true|false|null|public|private|protected|static|void|int|bool|string|var|async|await|else|if|for|foreach|class|readonly|Task)\b)""",
        RegexOptions.NonBacktracking);

    public static RenderFragment Highlight(string text)
    {
        var matches = Tokens.Matches(text);
        return builder =>
        {
            var offset = 0;
            foreach (Match match in matches)
            {
                builder.AddContent(0, text[offset..match.Index]);
                builder.OpenElement(1, "span");
                var kind = match.Groups["str"].Success ? "str" : match.Groups["comment"].Success ? "comment"
                    : match.Groups["tag"].Success ? "tag" : "key";
                builder.AddAttribute(2, "class", "syntax-" + kind);
                builder.AddContent(3, match.Value);
                builder.CloseElement();
                offset = match.Index + match.Length;
            }
            builder.AddContent(4, text[offset..]);
        };
    }
}
