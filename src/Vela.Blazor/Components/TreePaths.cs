namespace Vela.Blazor;

internal sealed record TreeSelection(IReadOnlySet<string> Keys, bool Multiple, bool LeafOnly, string? Search);

internal sealed class TreePaths
{
    private readonly Dictionary<string, (VTreeNode Node, string? Parent)> nodes = new();

    public TreePaths(IReadOnlyList<VTreeNode> roots)
    {
        var pending = new Stack<(VTreeNode Node, string? Parent)>();
        foreach (var node in roots) pending.Push((node, null));
        while (pending.TryPop(out var entry))
        {
            if (string.IsNullOrWhiteSpace(entry.Node.Key) || !nodes.TryAdd(entry.Node.Key, entry))
                throw new ArgumentException("Provide unique non-empty node keys.");
            if (entry.Node.Children is { } children)
                foreach (var child in children) pending.Push((child, entry.Node.Key));
        }
    }

    public IReadOnlyList<VTreeNode> Filter(IReadOnlyList<VTreeNode> roots, string term, out string[] expanded)
    {
        // Keep the full ancestry of each hit. Stop as soon as a shared ancestor is known.
        var parents = new HashSet<string>();
        var matches = new HashSet<string>();
        foreach (var (node, parent) in nodes.Values)
        {
            if (!node.Label.Contains(term, StringComparison.CurrentCultureIgnoreCase)) continue;
            matches.Add(node.Key);
            var key = parent;
            while (key is not null && parents.Add(key)) key = nodes[key].Parent;
        }
        expanded = [.. parents];

        // Build the filtered view iteratively. A matching branch retains its children for browsing.
        var result = new List<VTreeNode>();
        var pending = new Stack<(IReadOnlyList<VTreeNode> Source, List<VTreeNode> Target)>();
        pending.Push((roots, result));
        while (pending.TryPop(out var level))
        {
            foreach (var node in level.Source)
            {
                if (matches.Contains(node.Key)) level.Target.Add(node);
                else if (parents.Contains(node.Key) && node.Children is { } children)
                {
                    var filtered = new List<VTreeNode>();
                    level.Target.Add(node with { Children = filtered });
                    pending.Push((children, filtered));
                }
            }
        }
        return result;
    }

    public List<VTreeNode> Path(string? key)
    {
        var path = new List<VTreeNode>();
        while (key is not null && nodes.TryGetValue(key, out var entry))
        {
            path.Add(entry.Node);
            key = entry.Parent;
        }
        path.Reverse();
        return path;
    }
}
