using System.Globalization;
using System.Text;

namespace Vela.Blazor;

public static class VGridCsv
{
    public static string Write<TItem>(IReadOnlyList<VGridColumn<TItem>> columns, IEnumerable<TItem> rows)
    {
        var output = new StringBuilder();
        void Line(IEnumerable<object?> cells)
        {
            var first = true;
            foreach (var value in cells)
            {
                if (!first) output.Append(',');
                first = false;
                var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
                var trimmed = text.AsSpan().TrimStart();
                output.Append('"');
                if (value is not (decimal or float or double or int or long or short or sbyte)
                    && !trimmed.IsEmpty && trimmed[0] is '=' or '+' or '-' or '@') output.Append('\'');
                output.Append(text.Replace("\"", "\"\"")).Append('"');
            }
            output.Append("\r\n");
        }
        Line(columns.Select(c => c.Title));
        foreach (var item in rows) Line(columns.Select(c => c.Value(item)));
        return output.ToString();
    }
}
