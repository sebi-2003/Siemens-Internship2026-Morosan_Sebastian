using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class ItemService : IItemService
{
    private readonly IItemReader _itemReader;

    public ItemService(IItemReader itemReader)
    {
        _itemReader = itemReader;
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _itemReader.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _itemReader.GetAllAsync();
    }

    public async Task<IEnumerable<Item>> GetFirstPassingActiveAsync(int n)
    {
        if (n <= 0)
        {
            return Enumerable.Empty<Item>();
        }

        var items = await _itemReader.GetAllAsync();

        return items
            .Where(item => item.Value >= 5 && item.IsActive)
            .Take(n)
            .ToList();
    }
}