using SalesOrderAPI.Application.DTOs;

namespace SalesOrderAPI.Application.Interfaces;

public interface IClientService
{
    Task<List<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClientLookupDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClientLookupDto> CreateAsync(CreateClientDto request, CancellationToken cancellationToken = default);
}
