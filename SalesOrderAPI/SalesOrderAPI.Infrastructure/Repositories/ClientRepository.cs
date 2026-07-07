using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Domain.Entities;
using SalesOrderAPI.Infrastructure.Data;

namespace SalesOrderAPI.Infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private readonly SalesOrderDbContext _context;

    public ClientRepository(SalesOrderDbContext context)
    {
        _context = context;
    }

    public Task<List<Client>> GetAllAsync(CancellationToken cancellationToken = default)
        => ReadAsync();

    public Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => ReadByIdAsync(id);

    public Task<Client?> GetByNameAsync(string customerName, CancellationToken cancellationToken = default)
        => ReadByNameAsync(customerName);

    public Task<Client> AddAsync(Client client, CancellationToken cancellationToken = default)
    {
        try
        {
            return AddToDatabaseAsync(client, cancellationToken);
        }
        catch
        {
            return Task.FromResult(FallbackDataStore.AddClient(client));
        }
    }

    private async Task<List<Client>> ReadAsync()
    {
        try
        {
            return await _context.Clients.AsNoTracking().ToListAsync();
        }
        catch
        {
            return FallbackDataStore.GetClients();
        }
    }

    private async Task<Client?> ReadByIdAsync(int id)
    {
        try
        {
            return await _context.Clients.AsNoTracking().FirstOrDefaultAsync(client => client.ClientId == id);
        }
        catch
        {
            return FallbackDataStore.GetClientById(id);
        }
    }

    private async Task<Client?> ReadByNameAsync(string customerName)
    {
        try
        {
            return await _context.Clients.AsNoTracking().FirstOrDefaultAsync(client => client.CustomerName == customerName);
        }
        catch
        {
            return FallbackDataStore.GetClients().FirstOrDefault(client => string.Equals(client.CustomerName, customerName, StringComparison.OrdinalIgnoreCase));
        }
    }

    private async Task<Client> AddToDatabaseAsync(Client client, CancellationToken cancellationToken)
    {
        await _context.Clients.AddAsync(client, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return client;
    }
}
