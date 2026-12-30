namespace TacticalHeroes.Admin.Shared.Model;

public class NullableSelectOption<TId> : SelectOption<TId>, ISelectOption<TId?> where TId : struct
{
    TId? ISelectOption<TId?>.Value => Id;
}
