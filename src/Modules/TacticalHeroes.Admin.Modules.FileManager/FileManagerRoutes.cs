namespace TacticalHeroes.Admin.Modules.FileManager;

public static class FileManagerRoutes
{
    public const string Folders = "/folders";

    public const string CreateFolder = $"{Folders}/new";

    public const string FolderTemplate = $"{Folders}/{{Id:guid}}";

    public static string Folder(Guid id) => $"{Folders}/{id:D}";
}
