using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace ExpenseTrackerUI.Components.Pages.CategoryPage;

public partial class Categories
{
    public List<Category> categories = new();
    [Inject] private ICategoryClient _categoryClient { get; set; } = default!;
    [Inject] private IJSRuntime _jsRuntime { get; set; } = default!;
    [Inject] private ProtectedSessionStorage _sessionStorage { get; set; } = default!;
    [Inject] private IUserSession _userSession { get; set; } = default!;
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        var stored = await _sessionStorage.GetAsync<string>("authToken");
        if (stored.Success && string.IsNullOrEmpty(stored.Value))
            _userSession.SetToken(stored.Value);
        await GetCategoriesAsync();
        StateHasChanged();
    }

    private async Task GetCategoriesAsync()
    {
        categories = await _categoryClient.GetCategories();
    }

    private async Task DeleteAsync(Guid id)
    {
        var ok = await _jsRuntime.InvokeAsync<bool>("confirm", "Delete this category?");
        if (!ok) return;

        try
        {
            await _categoryClient.DeleteCategory(id);
            StateHasChanged();
            await GetCategoriesAsync();
        }
        catch (HttpRequestException ex)
        {
            await _jsRuntime.InvokeVoidAsync("alert", $"Can't delete: This category is linked to operation");
        }
    }
}