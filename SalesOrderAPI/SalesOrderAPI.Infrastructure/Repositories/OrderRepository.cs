using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Domain.Entities;
using SalesOrderAPI.Infrastructure.Data;

namespace SalesOrderAPI.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly SalesOrderDbContext _context;

    public OrderRepository(SalesOrderDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Order> Items, int TotalCount)> GetPagedAsync(string? search, string? orderNumber, string? sortBy, string? sortDirection, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(order => order.Client)
                .Include(order => order.OrderDetails)
                    .ThenInclude(detail => detail.Item)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(order => order.Client != null && order.Client.CustomerName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(orderNumber) && int.TryParse(orderNumber, out var parsedOrderId))
            {
                query = query.Where(order => order.OrderId == parsedOrderId);
            }

            var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            query = (sortBy?.ToLowerInvariant(), descending) switch
            {
                ("customer", false) => query.OrderBy(order => order.Client!.CustomerName),
                ("customer", true) => query.OrderByDescending(order => order.Client!.CustomerName),
                ("date", false) => query.OrderBy(order => order.OrderDate),
                ("date", true) => query.OrderByDescending(order => order.OrderDate),
                ("subtotal", false) => query.OrderBy(order => order.SubTotal),
                ("subtotal", true) => query.OrderByDescending(order => order.SubTotal),
                ("tax", false) => query.OrderBy(order => order.TaxTotal),
                ("tax", true) => query.OrderByDescending(order => order.TaxTotal),
                ("grandtotal", false) => query.OrderBy(order => order.GrandTotal),
                ("grandtotal", true) => query.OrderByDescending(order => order.GrandTotal),
                _ => query.OrderByDescending(order => order.OrderDate)
            };

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
        catch
        {
            return FallbackDataStore.GetOrdersPaged(search, orderNumber, sortBy, sortDirection, pageNumber, pageSize);
        }
    }

    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => ReadByIdAsync(id);

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Orders.AddAsync(order, cancellationToken);
            return order;
        }
        catch
        {
            return FallbackDataStore.AddOrder(order);
        }
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            _context.Orders.Update(order);
        }
        catch
        {
            FallbackDataStore.UpdateOrder(order);
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            _context.Orders.Remove(order);
        }
        catch
        {
            FallbackDataStore.DeleteOrder(order.OrderId);
        }
        return Task.CompletedTask;
    }

    private async Task<Order?> ReadByIdAsync(int id)
    {
        try
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(order => order.Client)
                .Include(order => order.OrderDetails)
                    .ThenInclude(detail => detail.Item)
                .FirstOrDefaultAsync(order => order.OrderId == id);
        }
        catch
        {
            return FallbackDataStore.GetOrderById(id);
        }
    }
}
