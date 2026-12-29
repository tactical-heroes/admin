namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

public sealed class FolderOption : IEquatable<FolderOption>
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool Equals(FolderOption? other) => other is not null && Id == other.Id && Name == other.Name;

    public override bool Equals(object? obj) => Equals(obj as FolderOption);

    public override int GetHashCode() => HashCode.Combine(Id, Name);
}
