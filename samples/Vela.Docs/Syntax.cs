using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace Vela.Docs;

internal static class Syntax
{
    private static readonly Regex Tokens = new(
        """(?<str>"(?:\\.|[^"\\\r\n])*"|'[^'\r\n]*'|#[a-fA-F0-9]{3,8}\b)|(?<comment>//[^\n]*|@\*[\s\S]*?\*@|<!--[\s\S]*?-->)|(?<tag></?[A-Za-z][\w.]*|--vela-[\w-]+)|(?<key>@[\w-]+|\b(?:dotnet|using|new|return|true|false|null|public|private|protected|static|void|int|bool|string|var|async|await|else|if|for|foreach|class|readonly|Task)\b)""",
        RegexOptions.NonBacktracking);

    // One static frame per snippet keeps hundreds of token frames out of navigation batches.
    public static MarkupString Highlight(string text)
    {
        var html = new StringBuilder(text.Length);
        var offset = 0;
        foreach (Match match in Tokens.Matches(text))
        {
            // Only the fixed span and token class are markup. Always encode playground input.
            html.Append(WebUtility.HtmlEncode(text[offset..match.Index]));
            var kind = match.Groups["str"].Success ? "str" : match.Groups["comment"].Success ? "comment"
                : match.Groups["tag"].Success ? "tag" : "key";
            html.Append("<span class=\"syntax-").Append(kind).Append("\">")
                .Append(WebUtility.HtmlEncode(match.Value)).Append("</span>");
            offset = match.Index + match.Length;
        }
        html.Append(WebUtility.HtmlEncode(text[offset..]));
        return new MarkupString(html.ToString());
    }
}
