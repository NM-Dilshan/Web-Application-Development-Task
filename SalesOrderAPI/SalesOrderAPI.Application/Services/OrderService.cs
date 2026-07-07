using AutoMapper;
using SalesOrderAPI.Application.DTOs;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Common.Exceptions;
using SalesOrderAPI.Common.Helpers;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<OrderListDto>> GetPagedAsync(string? search, string? orderNumber, string? sortBy, string? sortDirection, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var (orders, totalCount) = await _unitOfWork.Orders.GetPagedAsync(search, orderNumber, sortBy, sortDirection, pageNumber, pageSize, cancellationToken);
        return new PagedResultDto<OrderListDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = _mapper.Map<List<OrderListDto>>(orders)
        };
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken);
        return order is null ? null : _mapper.Map<OrderResponseDto>(order);
    }

    public async Task<OrderResponseDto> CreateAsync(OrderRequestDto request, CancellationToken cancellationToken = default)
    {
        await ValidateOrderRequestAsync(request, cancellationToken);

        var order = await BuildOrderAsync(request, cancellationToken);
        await _unitOfWork.Orders.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdOrder = await _unitOfWork.Orders.GetByIdAsync(order.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order {order.OrderId} was not found after creation.");

        return _mapper.Map<OrderResponseDto>(createdOrder);
    }

    public async Task<OrderResponseDto> UpdateAsync(int id, OrderRequestDto request, CancellationToken cancellationToken = default)
    {
        await ValidateOrderRequestAsync(request, cancellationToken);

        var existingOrder = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order {id} not found.");

        existingOrder.ClientId = request.ClientId;
        existingOrder.OrderDate = request.OrderDate;
        existingOrder.OrderDetails.Clear();

        var order = await BuildOrderAsync(request, cancellationToken);
        existingOrder.SubTotal = order.SubTotal;
        existingOrder.TaxTotal = order.TaxTotal;
        existingOrder.GrandTotal = order.GrandTotal;

        foreach (var detail in order.OrderDetails)
        {
            existingOrder.OrderDetails.Add(detail);
        }

        await _unitOfWork.Orders.UpdateAsync(existingOrder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedOrder = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order {id} was not found after update.");

        return _mapper.Map<OrderResponseDto>(updatedOrder);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order {id} not found.");

        await _unitOfWork.Orders.DeleteAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateOrderRequestAsync(OrderRequestDto request, CancellationToken cancellationToken)
    {
        if (request.ClientId <= 0)
        {
            throw new BadRequestException("Customer is required.");
        }

        if (request.OrderDetails is null || request.OrderDetails.Count == 0)
        {
            throw new BadRequestException("At least one item is required.");
        }

        var client = await _unitOfWork.Clients.GetByIdAsync(request.ClientId, cancellationToken);
        if (client is null)
        {
            throw new NotFoundException($"Customer {request.ClientId} not found.");
        }

        foreach (var detail in request.OrderDetails)
        {
            if (detail.Quantity <= 0)
            {
                throw new BadRequestException("Quantity must be greater than zero.");
            }

            if (detail.TaxRate < 0)
            {
                throw new BadRequestException("Tax rate must be greater than or equal to zero.");
            }

            var item = await _unitOfWork.Items.GetByIdAsync(detail.ItemId, cancellationToken)
                ?? throw new NotFoundException($"Item {detail.ItemId} not found.");
        }
    }

    private async Task<Order> BuildOrderAsync(OrderRequestDto request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            ClientId = request.ClientId,
            OrderDate = request.OrderDate == default ? DateTime.UtcNow : request.OrderDate
        };

        decimal subTotal = 0;
        decimal taxTotal = 0;

        foreach (var detailRequest in request.OrderDetails)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(detailRequest.ItemId, cancellationToken)
                ?? throw new NotFoundException($"Item {detailRequest.ItemId} not found.");

            var exclAmount = CalculationHelper.Round(detailRequest.Quantity * item.Price);
            var taxAmount = CalculationHelper.Round(exclAmount * detailRequest.TaxRate / 100m);
            var inclAmount = CalculationHelper.Round(exclAmount + taxAmount);

            order.OrderDetails.Add(new OrderDetail
            {
                ItemId = item.ItemId,
                Quantity = detailRequest.Quantity,
                Price = item.Price,
                TaxRate = detailRequest.TaxRate,
                ExclAmount = exclAmount,
                TaxAmount = taxAmount,
                InclAmount = inclAmount,
                Note = detailRequest.Note
            });

            subTotal += exclAmount;
            taxTotal += taxAmount;
        }

        order.SubTotal = CalculationHelper.Round(subTotal);
        order.TaxTotal = CalculationHelper.Round(taxTotal);
        order.GrandTotal = CalculationHelper.Round(subTotal + taxTotal);

        return order;
    }
}
