using SalesOrderAPI.Application.DTOs;

namespace SalesOrderAPI.Application.Interfaces;

public interface IItemService
{
    Task<List<ItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ItemLookupDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ItemLookupDto?> GetByCodeAsync(string itemCode, CancellationToken cancellationToken = default);
    Task<ItemLookupDto?> GetByDescriptionAsync(string description, CancellationToken cancellationToken = default);
    Task<ItemLookupDto> CreateAsync(CreateItemDto request, CancellationToken cancellationToken = default);
}
