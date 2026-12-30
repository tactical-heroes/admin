using System.Security.Claims;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

internal static class FolderAccess
{
    extension(ClaimsPrincipal user)
    {
        public bool CanCreatePersonalFolders => user.HasPermission(Permissions.PersonalFiles.CreateAll) ||
            (user.CurrentUserId.HasValue && user.HasPermission(Permissions.PersonalFiles.CreateOwn));

        public bool CanUpdatePersonalFolders => user.HasPermission(Permissions.PersonalFiles.UpdateAll) ||
            (user.CurrentUserId.HasValue && user.HasPermission(Permissions.PersonalFiles.UpdateOwn));

        public bool CanReadFolder(string type, Guid? owner) => type switch
        {
            FolderTypes.Avatar => user.HasPermission(Permissions.Avatars.Read),
            FolderTypes.Personal => user.HasPermission(Permissions.PersonalFiles.ReadAll) ||
                (user.IsOwnFolder(owner) && user.HasPermission(Permissions.PersonalFiles.ReadOwn)),
            _ => false,
        };

        public bool CanUpdateFolder(string type, Guid? owner) => type switch
        {
            FolderTypes.Avatar => user.HasPermission(Permissions.Avatars.Update),
            FolderTypes.Personal => user.HasPermission(Permissions.PersonalFiles.UpdateAll) ||
                (user.IsOwnFolder(owner) && user.HasPermission(Permissions.PersonalFiles.UpdateOwn)),
            _ => false,
        };

        public bool CanDeleteFolder(string type, Guid? filteredOwner) => type switch
        {
            FolderTypes.Avatar => user.HasPermission(Permissions.Avatars.Delete),
            FolderTypes.Personal => user.HasPermission(Permissions.PersonalFiles.DeleteAll) ||
                (user.HasPermission(Permissions.PersonalFiles.DeleteOwn) &&
                    (!user.HasPermission(Permissions.PersonalFiles.ReadAll) || user.IsOwnFolder(filteredOwner))),
            _ => false,
        };

        private bool IsOwnFolder(Guid? owner) => owner.HasValue && owner == user.CurrentUserId;
    }
}
