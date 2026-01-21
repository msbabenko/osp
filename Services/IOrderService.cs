using Osp.Models;
using Osp.Models.DTO;

namespace Osp.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId, Guid userId, UserRole role);
        Task<List<OrderResponseDto>> GetCustomerOrdersAsync(Guid customerId);
        Task<List<OrderResponseDto>> GetAllOrdersAsync(); //Admin
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto, Guid customerId);
        Task<OrderResponseDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto, Guid userId, UserRole role);
        Task DeleteOrderAsync(Guid orderId, Guid userId, UserRole role);
    }
}
