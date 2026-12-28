namespace Vela.Blazor;

public sealed record VTreeNode(string Key, string Label, IReadOnlyList<VTreeNode>? Children = null, bool Disabled = false);
