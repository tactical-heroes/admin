namespace TacticalHeroes.Admin.Shared.Model;

public class SelectOption<TId>
{
    public TId Id { get; set; } = default!;

    public string Name { get; set; } = string.Empty;
}
