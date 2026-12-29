using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;
using TacticalHeroes.Admin.Shared.Errors;
using TacticalHeroes.Admin.Shared.Ui.Common;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

public partial class OwnerSelect(OwnerOptionsApi ownerOptionsApi) : CancelableComponentBase
{
    private const int MaxItems = 25;

    [Parameter]
    public Guid? Value { get; set; }

    [Parameter]
    public EventCallback<Guid?> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<Guid?>>? For { get; set; }

    [Parameter]
    public Guid? CurrentUserId { get; set; }

    [Parameter]
    public bool CanSearch { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Error { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    private IReadOnlyList<OwnerSelectOption> Options { get; set; } = [];

    private string? SearchError { get; set; }

    private async Task<IEnumerable<Guid?>> SearchAsync(string? search, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        using var source = CancellationTokenSource.CreateLinkedTokenSource(LifetimeToken, cancellationToken);
        var result = await ownerOptionsApi.SearchAsync(search, MaxItems, source.Token);
        source.Token.ThrowIfCancellationRequested();

        SearchError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
        Options = result.IsSuccess ? result.Value : [];
        if (search is null && CurrentUserId is { } id && Options.All(option => option.Id != id))
        {
            Options = [new() { Id = id, Name = "Я" }, .. Options];
        }

        await InvokeAsync(StateHasChanged);
        return Options.Select(option => (Guid?)option.Id);
    }
}
