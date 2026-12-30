using FluentValidation;

using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

public sealed class UpdateFolderFormModelValidator
    : MudFormValidator<UpdateFolderFormModel>
{
    public UpdateFolderFormModelValidator()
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

        RuleFor(folder => folder.AllowedFileType)
            .NotNull()
            .WithMessage("Выберите тип файлов")
            .IsInEnum()
            .WithMessage("Выберите допустимый тип файлов");

        RuleFor(folder => folder.UserId)
            .Must(id => id.HasValue && id != Guid.Empty)
            .When(folder => folder.AllowedFileType == FileType.Personal)
            .WithMessage("Выберите владельца папки");
    }
}
