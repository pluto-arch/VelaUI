namespace Vela.Blazor;

/// <summary>Use comparable values of one type for a sortable column.</summary>
public sealed record VGridColumn<TItem>(string Key, string Title, Func<TItem, object?> Value,
    bool Sortable = true, bool Searchable = true);

public sealed record VGridCell<TItem>(TItem Item, VGridColumn<TItem> Column, object? Value);

/// <summary>One-based page. Apply search and ordering before paging.</summary>
public sealed record VGridQuery(int Page, int PageSize, string Search, string? SortKey, bool Descending);

public sealed record VGridResult<TItem>(IReadOnlyList<TItem> Items, int TotalCount);
