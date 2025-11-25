using System.Text;
using System.Text.Json;
using Domain.Interfaces;
using Domain.Models;

namespace DataAccess.Clients;

public class OperationClient : IOperationClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;
    public OperationClient(HttpClient client)
    {
        _client = client;
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }


    public async Task<List<Operation>> GetOperations()
    { 
        using (var response = await _client.GetAsync("/api/Operation/GetOperations",
                   HttpCompletionOption.ResponseContentRead))
        {
            var body = await response.Content.ReadAsStringAsync();
            var operations = JsonSerializer.Deserialize<List<Operation>>(body, _options) ?? new List<Operation>();
            return operations;
        }
    }

    public async Task<Operation> GetById(Guid id)
    {
        using (var response = await _client.GetAsync($"/api/Operation/GetById/{id}",
                   HttpCompletionOption.ResponseContentRead))
        {
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            var operation = await JsonSerializer.DeserializeAsync<Operation>(stream, _options);
            return operation;
        }
    }
    public async Task CreateOperation(Operation operation)
    {
        var json = JsonSerializer.Serialize(operation);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/Operation/AddOperation", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteOperation(Guid Id)
    {
        var response = await _client.DeleteAsync($"/api/Operation/Delete/{Id}");
        response.EnsureSuccessStatusCode();
    }


    public async Task UpdateOperation(Guid Id, Operation operation)
    {
        var json = JsonSerializer.Serialize(operation);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PutAsync($"/api/Operation/UpdateById/{Id}",content);
        response.EnsureSuccessStatusCode();
    }
}