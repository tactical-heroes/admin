namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

public static class FolderTypes
{
    public const string Avatar = "Avatar";
    public const string Personal = "Personal";

    public static string Label(string type) => type switch
    {
        Avatar => "Аватары",
        Personal => "Личные файлы",
        _ => type,
    };
}
