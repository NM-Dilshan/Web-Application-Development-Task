namespace SalesOrderAPI.Application.Interfaces;

public interface IUnitOfWork
{
    IClientRepository Clients { get; }
    IItemRepository Items { get; }
    IOrderRepository Orders { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
