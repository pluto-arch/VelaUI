---
name: vela-data
description: Build Vela.Blazor VDataGrid or VTable views with remote paging, sorting, selection, editing or virtualization. 用于 Vela 数据表格、远程分页和虚拟滚动。
---

# Data views

Choose one data source. Define a stable unique RowKey independent of display order. Keep column keys consistent with the server's allowlist of sortable fields.

- For [paged queries](references/GridRemote.razor.txt), bind ItemsProvider. VGridQuery.Page starts at 1. Filter and sort before paging, and return the total filtered count before taking a page. Pass the supplied cancellation token to the data source. The sample's simulated failure demonstrates retry via RefreshAsync.
- For [remote windows](references/GridStream.razor.txt), use WindowProvider with VirtualHeight and a fixed RowHeight. StartIndex is zero-based. Honor Count and return the total, including for an empty window. Use a deterministic tie-breaker to prevent duplicates.
- For [selection](references/GridSelection.razor.txt), persist keys across rerenders. On a data refresh, reconcile selection with the application’s policy for rows outside the current page.

Try a search that yields no rows, rapid changes with responses arriving out of order, and a retry after a failed request. Check the same logical row keeps its identity after sorting.
