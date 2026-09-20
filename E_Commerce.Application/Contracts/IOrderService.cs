using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Orders;

namespace E_Commerce.Application.Contracts
{
    public interface IOrderService
    {
        Task<Result<OrderReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default);
        Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForUsersAsync(string email, CancellationToken ct = default);
        Task<Result<OrderReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync(CancellationToken ct = default);

        // ===== Admin operations =====
        Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersAsync(CancellationToken ct = default);
        Task<Result<OrderReturnDto>> UpdateOrderStatusAsync(Guid id, string status, CancellationToken ct = default);
    }
}