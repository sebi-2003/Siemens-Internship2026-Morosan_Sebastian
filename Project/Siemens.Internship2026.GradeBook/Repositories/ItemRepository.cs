using System.Net.Http.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class ItemRepository : IItemReader
{
    private const string ItemsEndpoint = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1...";

    private readonly HttpClient _httpClient;

    public ItemRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        var items = await GetAllAsync();

        return items.FirstOrDefault(item => item.Id == id);
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        var items = await _httpClient.GetFromJsonAsync<List<Item>>(ItemsEndpoint);

        return items ?? new List<Item>();
    }
}