using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.AuthPages;

public partial class RegistrationPage
{
    public UserRegister user = new UserRegister();
    [Inject] private IAuthClient _authClient { get; set; } = default!;
    [Inject] private NavigationManager _navigationManager { get; set; } = default!;
    public string ErrorMessage { get; set; } = "";
    public string SuccessMessage { get; set; } = "";

    private async Task Register()
    {
        var (success, result) = await _authClient.Register(user);
        if (!success)
        {
            ErrorMessage = result;
        }
        else
        {
            SuccessMessage = result;
            _navigationManager.NavigateTo("/login");
        }
    }
}