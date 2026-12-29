using FluentValidation;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;

public sealed class CreateFolderFormModelValidator
    : MudFormValidator<CreateFolderFormModel>
{
    public CreateFolderFormModelValidator()
    {
        RuleFor(folder => folder.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Укажите название папки")
            .MaximumLength(255)
            .WithMessage("Название папки не должно превышать 255 символов")
            .Must(name => name.Trim() is not ("." or "..") && !name.Contains('/') &&
                !name.Contains('\\') && !name.Any(char.IsControl))
            .WithMessage("Укажите название без путей и управляющих символов");

        RuleFor(folder => folder.UserId)
            .Must(id => id.HasValue && id != Guid.Empty)
            .When(folder => folder.AllowedFileType == FolderTypes.Personal)
            .WithMessage("Выберите владельца папки");
    }
}
