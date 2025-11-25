using System.Text;
using System.Text.Json;
using Domain.Interfaces;
using Domain.Models;

namespace DataAccess.Clients;

public class AuthClient : IAuthClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;
    public AuthClient(HttpClient client)
    {
        _client = client;
        _options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};
    }

    public async Task<(bool Success, string Message)> Register(UserRegister user)
    {
        var json = JsonSerializer.Serialize(user, _options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/Account/Register", content);
        if (response.IsSuccessStatusCode)
        {
            return (true, "Registration Successful");
        }
        var error = await response.Content.ReadAsStringAsync();
        return (false, error);
    }

    public async Task<(bool Success, string Message)>Login(UserLogin userLogin)
    {
        var json = JsonSerializer.Serialize(userLogin, _options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/Account/Login", content);
        if (response.IsSuccessStatusCode)
        {
            var token = await response.Content.ReadAsStringAsync();
            return (true, token);
        }
        var error = await response.Content.ReadAsStringAsync();
        return (false, error);
        
    }
}