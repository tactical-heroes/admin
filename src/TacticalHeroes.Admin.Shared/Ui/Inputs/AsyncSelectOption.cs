namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public abstract class AsyncSelectOption<TId, TOption>(
    Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAsync,
    string label,
    string emptyText,
    string? createHref = null,
    string createText = "Создать") : AsyncSelectInput<TId, TOption>(label, emptyText, createHref, createText)
    where TId : notnull
    where TOption : SelectOption<TId>
{
    protected AsyncSelectOption(
        Func<CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAllAsync,
        string label,
        string emptyText,
        string? helperText = null) : this(CreateLocalSearch(loadAllAsync), label, emptyText)
    {
        HelperText = helperText;
    }

    protected override Task<Result<IReadOnlyList<TOption>>> LoadOptionsAsync(
        string? search, int limit, CancellationToken cancellationToken) =>
        loadAsync(search, limit, cancellationToken);

    protected override TId GetOptionId(TOption option) => option.Id;

    protected override string GetOptionName(TOption option) => option.Name;

    private static Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> CreateLocalSearch(
        Func<CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAllAsync)
    {
        IReadOnlyList<TOption>? catalog = null;
        return async (search, _, cancellationToken) =>
        {
            if (catalog is null)
            {
                var result = await loadAllAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (result.IsFailure)
                {
                    return result;
                }

                catalog = result.Value;
            }

            return Result.Success<IReadOnlyList<TOption>>(search is null
                ? catalog
                : [.. catalog.Where(option => option.Name.Contains(search, StringComparison.OrdinalIgnoreCase))]);
        };
    }
}
