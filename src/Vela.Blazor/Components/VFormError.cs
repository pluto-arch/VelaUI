using Microsoft.AspNetCore.Components.Forms;

namespace Vela.Blazor;

/// <summary>Target the bound object, including a nested row. Omit the field for a form-wide error.</summary>
public sealed record VFormError(string Message, FieldIdentifier? Field = null);
