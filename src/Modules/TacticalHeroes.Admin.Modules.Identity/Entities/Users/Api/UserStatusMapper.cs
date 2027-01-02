using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.Identity.Entities.Users.Api;

internal static class UserStatusMapper
{
    public static IReadOnlyList<SelectOption<UserStatus>> ToValues(IReadOnlyCollection<UserStatusResponse> response)
    {
        List<SelectOption<UserStatus>> statuses = [];
        foreach (var item in response)
        {
            if (Enum.TryParse<UserStatus>(item.Name, ignoreCase: true, out var status) &&
                string.Equals(Enum.GetName(status), item.Name, StringComparison.OrdinalIgnoreCase))
            {
                statuses.Add(new() { Id = status, Name = item.DisplayName ?? item.Name });
            }
        }

        return statuses;
    }
}
