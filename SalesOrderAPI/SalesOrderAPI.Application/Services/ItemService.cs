using AutoMapper;
using SalesOrderAPI.Application.DTOs;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Common.Exceptions;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Services;

public sealed class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<ItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Items.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ItemDto>>(items.OrderBy(item => item.ItemCode));
    }

    public async Task<ItemLookupDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        return item is null ? null : _mapper.Map<ItemLookupDto>(item);
    }

    public async Task<ItemLookupDto?> GetByCodeAsync(string itemCode, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByCodeAsync(itemCode, cancellationToken);
        return item is null ? null : _mapper.Map<ItemLookupDto>(item);
    }

    public async Task<ItemLookupDto?> GetByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByDescriptionAsync(description, cancellationToken);
        return item is null ? null : _mapper.Map<ItemLookupDto>(item);
    }

    public async Task<ItemLookupDto> CreateAsync(CreateItemDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ItemCode))
        {
            throw new BadRequestException("Item code is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new BadRequestException("Description is required.");
        }

        if (request.Price <= 0)
        {
            throw new BadRequestException("Price must be greater than zero.");
        }

        var existingByCode = await _unitOfWork.Items.GetByCodeAsync(request.ItemCode.Trim(), cancellationToken);
        if (existingByCode is not null)
        {
            throw new BadRequestException("An item with the same code already exists.");
        }

        var existingByDescription = await _unitOfWork.Items.GetByDescriptionAsync(request.Description.Trim(), cancellationToken);
        if (existingByDescription is not null)
        {
            throw new BadRequestException("An item with the same description already exists.");
        }

        var item = _mapper.Map<Item>(request);
        var createdItem = await _unitOfWork.Items.AddAsync(item, cancellationToken);
        return _mapper.Map<ItemLookupDto>(createdItem);
    }
}
