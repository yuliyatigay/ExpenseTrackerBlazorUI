using System.Net.Http.Headers;
using System.Text.Json;
using Domain.Interfaces;
using Domain.Models;

namespace DataAccess.Clients;

public class ReportClient : IReportClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;
    private readonly IUserSession _userSession;
    public ReportClient(HttpClient client, IUserSession userSession)
    {
        _client = client;
        _userSession = userSession;
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }
    private async Task SetAuthorizationHeader()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _userSession.Token);
    }
    public async Task<Report> GetDailyReport(string date)
    {
        await SetAuthorizationHeader();
        using (var response = await _client.GetAsync($"/api/Report/DailyReport/{date}"))
        {
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            return JsonSerializer.Deserialize<Report>(stream, _options);
        }
    }

    public async Task<Report> GetPeriodReport(string startDate, string endDate)
    {
        await SetAuthorizationHeader();
        using (var response = await _client.GetAsync($"/api/Report/PeriodReport/{startDate}/{endDate}"))
        {
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            return JsonSerializer.Deserialize<Report>(stream, _options);
        }
    }
}