using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace ExpenseTrackerUI.Components.Pages.OperationPage;

public partial class Operations
{
    private List<Operation> items = new();
    [Inject] private IOperationClient _operationClient { get; set; } = default!;
    [Inject] private IJSRuntime _jsRuntime { get; set; } = default!;
    [Inject] private ProtectedSessionStorage _sessionStorage { get; set; } = default!;
    [Inject] private IUserSession _userSession { get; set; } = default!;
    protected override async Task OnInitializedAsync()
    {
        var stored = await _sessionStorage.GetAsync<string>("authToken");
        if (stored.Success && !string.IsNullOrWhiteSpace(stored.Value))
        {
            _userSession.SetToken(stored.Value);
        }
        await GetAsync();
        StateHasChanged();
    }

    private async Task GetAsync()
    {
        items = await _operationClient.GetOperations();
    }

    private async Task DeleteAsync(Guid id)
    {
        var ok = await _jsRuntime.InvokeAsync<bool>("confirm", "Delete this Operation?");
        if (!ok) return;
        try
        {
            await _operationClient.DeleteOperation(id);
            StateHasChanged();
            await GetAsync();
        }
        catch (HttpRequestException ex)
        {
            _jsRuntime.InvokeVoidAsync("alert", "Can't delete operation");
        }
        
    }
}