using Domain.Interfaces;

namespace ExpenseTrackerUI.Auth;

public class UserSession : IUserSession
{
    public string? Token { get; private set; }
    public void SetToken(string token) => Token = token;
    public void Clear() => Token = null;
}