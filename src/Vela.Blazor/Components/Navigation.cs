namespace Vela.Blazor;

public sealed record VSection(string Title, string Text);
public sealed record VLink(string Label, string Href);
public sealed record VMenu(string Label, IReadOnlyList<VMenuItem> Items);
