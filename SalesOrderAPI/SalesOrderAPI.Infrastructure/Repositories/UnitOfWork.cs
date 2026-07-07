using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Infrastructure.Data;

namespace SalesOrderAPI.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly SalesOrderDbContext _context;

    public UnitOfWork(SalesOrderDbContext context)
    {
        _context = context;
        Clients = new ClientRepository(context);
        Items = new ItemRepository(context);
        Orders = new OrderRepository(context);
    }

    public IClientRepository Clients { get; }
    public IItemRepository Items { get; }
    public IOrderRepository Orders { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
