using System.ComponentModel.DataAnnotations;

namespace TacticalHeroes.Admin.Shared.Authorization;

public enum PermissionMatch
{
    [Display(Name = "All permissions")]
    All = 0,

    [Display(Name = "Any permission")]
    Any = 1,
}
