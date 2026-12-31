---
name: vela-forms
description: Implement or fix Vela.Blazor EditForm and VForm validation, tree multi-select, date ranges and bound inputs. 用于 Vela 表单校验、树选择和日期范围。
---

# Forms and pickers

Use the existing form model and import `Vela.Blazor`. Read the matching Razor sample from this package.

- [Asynchronous validation](references/FormAsync.razor.txt) uses VForm with TModel, Model and OnValidSubmit. Return field errors using model property names. Pass the cancellation token through to remote checks. VForm supplies data annotations. With a plain EditForm, include DataAnnotationsValidator yourself.
- [Tree selection](references/TreeMultiple.razor.txt) uses globally unique node keys. Bind a single string key with `@bind-Value` or a string array with `Multiple @bind-Values`. Searchable expands matching ancestors. LeafOnly restricts selections. Test clearing a search with an existing selection.
- [Date ranges](references/RangeForm.razor.txt) bind `VDateRange?` and use DateOnly bounds. Keep the model nullable for a required field that starts empty. Use VField for labeling and associate the validation message with the bound property.

Interactive pickers and remote validation require interactivity. Preserve the submit and validation path for a static SSR form. Check an invalid submit, a successful save and a repeated click while saving.
