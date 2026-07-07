using AutoMapper;
using SalesOrderAPI.Application.DTOs;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Common.Exceptions;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Services;

public sealed class ClientService : IClientService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ClientService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clients = await _unitOfWork.Clients.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ClientDto>>(clients.OrderBy(client => client.CustomerName));
    }

    public async Task<ClientLookupDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await _unitOfWork.Clients.GetByIdAsync(id, cancellationToken);
        return client is null ? null : _mapper.Map<ClientLookupDto>(client);
    }

    public async Task<ClientLookupDto> CreateAsync(CreateClientDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            throw new BadRequestException("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Address) || string.IsNullOrWhiteSpace(request.City) || string.IsNullOrWhiteSpace(request.Phone) || string.IsNullOrWhiteSpace(request.Email))
        {
            throw new BadRequestException("Address, city, phone, and email are required.");
        }

        var existing = await _unitOfWork.Clients.GetByNameAsync(request.CustomerName.Trim(), cancellationToken);
        if (existing is not null)
        {
            throw new BadRequestException("A customer with the same name already exists.");
        }

        var client = _mapper.Map<Client>(request);
        var createdClient = await _unitOfWork.Clients.AddAsync(client, cancellationToken);
        return _mapper.Map<ClientLookupDto>(createdClient);
    }
}
