using Domain.Interfaces;
using Domain.Models;
using ExpenseTrackerUI.Auth;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.AuthPages;

public partial class LoginPage
{
    [Inject] public IAuthClient _authClient { get; set; } = default!;
    [Inject] public NavigationManager _navigation { get; set; } = default!;
    [Inject] public AuthStateProvider _stateProvider { get; set; } = default!;
    [Inject] public IUserSession _userSession { get; set; } = default!;
    public UserLogin user = new UserLogin();
    public string ErrorMessage { get; set; } = "";

    private async Task Login()
    {
        var (success, result) = await _authClient.Login(user);
        if (!success)
        {
            ErrorMessage = result;
            return;
        }

        _userSession.SetToken(result);
        await _stateProvider.UserAuthentificated(result);
        _navigation.NavigateTo("/");
    }
}