using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Domain.Entities;
using SalesOrderAPI.Infrastructure.Data;

namespace SalesOrderAPI.Infrastructure.Repositories;

public sealed class ItemRepository : IItemRepository
{
    private readonly SalesOrderDbContext _context;

    public ItemRepository(SalesOrderDbContext context)
    {
        _context = context;
    }

    public Task<List<Item>> GetAllAsync(CancellationToken cancellationToken = default)
        => ReadAsync();

    public Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => ReadByIdAsync(id);

    public Task<Item?> GetByCodeAsync(string itemCode, CancellationToken cancellationToken = default)
        => ReadByCodeAsync(itemCode);

    public Task<Item?> GetByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => ReadByDescriptionAsync(description);

    public Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default)
    {
        try
        {
            return AddToDatabaseAsync(item, cancellationToken);
        }
        catch
        {
            return Task.FromResult(FallbackDataStore.AddItem(item));
        }
    }

    private async Task<List<Item>> ReadAsync()
    {
        try
        {
            return await _context.Items.AsNoTracking().ToListAsync();
        }
        catch
        {
            return FallbackDataStore.GetItems();
        }
    }

    private async Task<Item?> ReadByIdAsync(int id)
    {
        try
        {
            return await _context.Items.AsNoTracking().FirstOrDefaultAsync(item => item.ItemId == id);
        }
        catch
        {
            return FallbackDataStore.GetItemById(id);
        }
    }

    private async Task<Item?> ReadByCodeAsync(string itemCode)
    {
        try
        {
            return await _context.Items.AsNoTracking().FirstOrDefaultAsync(item => item.ItemCode == itemCode);
        }
        catch
        {
            return FallbackDataStore.GetItemByCode(itemCode);
        }
    }

    private async Task<Item?> ReadByDescriptionAsync(string description)
    {
        try
        {
            return await _context.Items.AsNoTracking().FirstOrDefaultAsync(item => item.Description == description);
        }
        catch
        {
            return FallbackDataStore.GetItemByDescription(description);
        }
    }

    private async Task<Item> AddToDatabaseAsync(Item item, CancellationToken cancellationToken)
    {
        await _context.Items.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return item;
    }
}
