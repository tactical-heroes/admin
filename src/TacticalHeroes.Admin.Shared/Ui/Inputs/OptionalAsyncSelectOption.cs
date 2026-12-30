namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public abstract class OptionalAsyncSelectOption<TId, TOption>(string label, string emptyText)
    : AsyncSelectInput<TId?, TOption>(label, emptyText)
    where TId : struct
    where TOption : SelectOption<TId>
{
    protected override TId? GetOptionId(TOption option) => option.Id;

    protected override string GetOptionName(TOption option) => option.Name;
}
