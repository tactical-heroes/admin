namespace TacticalHeroes.Admin.Shared.Model;

public interface IEnumerationProvider<TEnumeration>
    where TEnumeration : struct, Enum
{
    Task<Result<IReadOnlyList<SelectOption<TEnumeration>>>> GetAllAsync(
        CancellationToken cancellationToken);
}
