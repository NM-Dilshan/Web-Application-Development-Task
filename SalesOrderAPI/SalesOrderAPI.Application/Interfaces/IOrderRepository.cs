using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Interfaces;

public interface IOrderRepository
{
    Task<(List<Order> Items, int TotalCount)> GetPagedAsync(string? search, string? orderNumber, string? sortBy, string? sortDirection, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    Task DeleteAsync(Order order, CancellationToken cancellationToken = default);
}
