namespace Vela.Blazor;

/// <summary>One option in VTabs. Value is a stable, unique key within the list.</summary>
public sealed record VTab(string Value, string Label, bool Disabled = false);
