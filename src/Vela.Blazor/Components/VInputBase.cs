using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Vela.Blazor;

public abstract class VInputBase<TValue> : InputBase<TValue>
{
    [CascadingParameter] private VelaLocale? LanguageSettings { get; set; }
    protected VelaLocale Locale => LanguageSettings ?? VelaLocale.Current;
    [CascadingParameter] protected VField? Field { get; set; }
    [Parameter] public VSize Size { get; set; } = VSize.Medium;

    private string? Attribute(string name) =>
        AdditionalAttributes?.TryGetValue(name, out var value) == true ? value?.ToString() : null;

    protected bool IsReadOnly => AdditionalAttributes?.Any(pair =>
        (pair.Key.Equals("disabled", StringComparison.OrdinalIgnoreCase) ||
         pair.Key.Equals("readonly", StringComparison.OrdinalIgnoreCase)) && pair.Value is not (false or null)) == true;

    protected string? InputId => Field?.Id ?? Attribute("id");
    protected string? Message => Field?.Error == null && Field != null
        ? EditContext?.GetValidationMessages(FieldIdentifier).FirstOrDefault() : null;
    protected string? Invalid => Field?.Error != null || Message != null ? "true" : Attribute("aria-invalid");
    protected string? DescribedBy
    {
        get
        {
            var ids = string.Join(" ", new[] {
                Attribute("aria-describedby"),
                Field?.Hint != null ? $"{InputId}-hint" : null,
                Field?.Error != null || Message != null ? $"{InputId}-error" : null
            }.Where(s => !string.IsNullOrWhiteSpace(s)));
            return ids.Length == 0 ? null : ids;
        }
    }
}
