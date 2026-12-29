using System.Security.Claims;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

public sealed class FolderAccess
{
    private readonly ClaimsPrincipal _user;

    public FolderAccess(ClaimsPrincipal user)
    {
        _user = user;
        string? subject = user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        CurrentUserId = Guid.TryParse(subject, out var id) ? id : null;
    }

    public Guid? CurrentUserId { get; }

    public bool ReadAvatars => Has(Permissions.Avatars.Read);

    public bool ReadAll => Has(Permissions.PersonalFiles.ReadAll);

    public bool ReadPersonal => ReadAll || Has(Permissions.PersonalFiles.ReadOwn);

    public bool ReadUsers => Has("identity.users.read");

    public bool CanWriteAvatars(bool create) => Has(create ? Permissions.Avatars.Create : Permissions.Avatars.Update);

    public bool CanChooseOwner(bool create) =>
        Has(create ? Permissions.PersonalFiles.CreateAll : Permissions.PersonalFiles.UpdateAll);

    public bool CanWritePersonal(bool create) => CanChooseOwner(create) ||
        (CurrentUserId.HasValue && Has(create ? Permissions.PersonalFiles.CreateOwn : Permissions.PersonalFiles.UpdateOwn));

    public bool CanRead(string type, Guid? owner) => type switch
    {
        FolderTypes.Avatar => ReadAvatars,
        FolderTypes.Personal => ReadAll || (ReadPersonal && IsOwn(owner)),
        _ => false,
    };

    public bool CanUpdate(FolderFormModel folder) => folder.AllowedFileType switch
    {
        FolderTypes.Avatar => CanWriteAvatars(false),
        FolderTypes.Personal => CanChooseOwner(false) || (IsOwn(folder.UserId) && Has(Permissions.PersonalFiles.UpdateOwn)),
        _ => false,
    };

    // The list omits owner IDs. Own-only deletion is safe to offer in an owner-scoped result.
    public bool CanDelete(string type, Guid? filteredOwner) => type switch
    {
        FolderTypes.Avatar => Has(Permissions.Avatars.Delete),
        FolderTypes.Personal => Has(Permissions.PersonalFiles.DeleteAll) ||
            (Has(Permissions.PersonalFiles.DeleteOwn) && (!ReadAll || IsOwn(filteredOwner))),
        _ => false,
    };

    private bool IsOwn(Guid? owner) => owner.HasValue && owner == CurrentUserId;

    private bool Has(string permission) => PermissionAccess.HasPermission(_user, permission);
}
