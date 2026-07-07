using SalesOrderAPI.Application.DTOs;

namespace SalesOrderAPI.Application.Interfaces;

public interface IOrderService
{
    Task<PagedResultDto<OrderListDto>> GetPagedAsync(string? search, string? orderNumber, string? sortBy, string? sortDirection, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<OrderResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderResponseDto> CreateAsync(OrderRequestDto request, CancellationToken cancellationToken = default);
    Task<OrderResponseDto> UpdateAsync(int id, OrderRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
