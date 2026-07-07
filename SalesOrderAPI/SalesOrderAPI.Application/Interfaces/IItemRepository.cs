using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Interfaces;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Item?> GetByCodeAsync(string itemCode, CancellationToken cancellationToken = default);
    Task<Item?> GetByDescriptionAsync(string description, CancellationToken cancellationToken = default);
    Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default);
}
