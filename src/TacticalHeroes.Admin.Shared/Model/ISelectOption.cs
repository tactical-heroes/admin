namespace TacticalHeroes.Admin.Shared.Model;

public interface ISelectOption<out TValue>
{
    TValue Value { get; }

    string Name { get; }
}
