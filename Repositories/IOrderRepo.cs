using Osp.Models;

namespace Osp.Repositories
{
    public interface IOrderRepo
    {
        Task<Order?> GetOrderByIdAsync(Guid id);
        IQueryable<Order> GetOrdersByCustomerIdAsync(Guid customerId);
        IQueryable<Order> GetAllOrdersAsync();
        Task<Order> CreateOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(Order order);
        Task<bool> OrderExistsAsync(Guid id);
    }
}
