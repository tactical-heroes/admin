namespace TacticalHeroes.Admin.Modules.FileManager;

public static class Permissions
{
    public const string Code = "file-manager";

    internal const string ReadUsers = "identity.users.read";

    public static class Avatars
    {
        public const string ResourceCode = "avatars";

        public const string Read = $"{Code}.{ResourceCode}.read";
        public const string Create = $"{Code}.{ResourceCode}.create";
        public const string Update = $"{Code}.{ResourceCode}.update";
        public const string Delete = $"{Code}.{ResourceCode}.delete";
    }

    public static class PersonalFiles
    {
        public const string ResourceCode = "personal-files";

        public const string ReadOwn = $"{Code}.{ResourceCode}.read.own";
        public const string ReadAll = $"{Code}.{ResourceCode}.read.all";
        public const string CreateOwn = $"{Code}.{ResourceCode}.create.own";
        public const string CreateAll = $"{Code}.{ResourceCode}.create.all";
        public const string UpdateOwn = $"{Code}.{ResourceCode}.update.own";
        public const string UpdateAll = $"{Code}.{ResourceCode}.update.all";
        public const string DeleteOwn = $"{Code}.{ResourceCode}.delete.own";
        public const string DeleteAll = $"{Code}.{ResourceCode}.delete.all";
    }

    public static IReadOnlyList<string> All { get; } =
    [
        Avatars.Read,
        Avatars.Create,
        Avatars.Update,
        Avatars.Delete,
        PersonalFiles.ReadOwn,
        PersonalFiles.ReadAll,
        PersonalFiles.CreateOwn,
        PersonalFiles.CreateAll,
        PersonalFiles.UpdateOwn,
        PersonalFiles.UpdateAll,
        PersonalFiles.DeleteOwn,
        PersonalFiles.DeleteAll
    ];
}
