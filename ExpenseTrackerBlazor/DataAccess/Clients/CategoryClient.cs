using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Domain.Interfaces;
using Domain.Models;

namespace DataAccess.Clients;

public class CategoryClient : ICategoryClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;
    private readonly IUserSession _userSession;
    
    public CategoryClient(HttpClient client, IUserSession userSession)
    {
        _client = client;
        _userSession = userSession;
        _options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};
        
    }
    private async Task SetAuthorizationHeader()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _userSession.Token);
    }
    public async Task<List<Category>> GetCategories()
    {
        await SetAuthorizationHeader();
        using (var response = await _client.GetAsync("/api/Category/GetAll",
                   HttpCompletionOption.ResponseContentRead))
        {
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            var categories = await JsonSerializer.DeserializeAsync<List<Category>>(stream, _options);
            return categories;
        }
    }

    public async Task<Category> CreateCategory(Category category)
    {
        await SetAuthorizationHeader();
        var json = JsonSerializer.Serialize(category, _options);
        var content = new StringContent(json, Encoding.UTF8 , "application/json");
        var response = _client.PostAsync("/api/Category/AddCategory",content).Result;
        response.EnsureSuccessStatusCode();
        return await JsonSerializer.DeserializeAsync<Category>(response.Content.ReadAsStreamAsync().Result, _options);
    }

    public async Task DeleteCategory(Guid Id)
    {
        await SetAuthorizationHeader(); 
        var response = await _client.DeleteAsync($"/api/Category/Delete/{Id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateCategory(Guid Id, Category category)
    {
        await SetAuthorizationHeader();
        var json = JsonSerializer.Serialize(category, _options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PutAsync($"/api/Category/UpdateById/{Id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task<Category> GetById(Guid id)
    {
        await SetAuthorizationHeader();
        using (var response = await _client.GetAsync($"/api/Category/GetById/{id}",
                   HttpCompletionOption.ResponseContentRead))
        {
            response.EnsureSuccessStatusCode();
            var stream = response.Content.ReadAsStream();
            var category = await JsonSerializer.DeserializeAsync<Category>(stream, _options);
            return category;
        }
    }
}