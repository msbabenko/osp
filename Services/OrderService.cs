using Microsoft.EntityFrameworkCore;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Repositories;

namespace Osp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IProductRepo _productRepo;

        public OrderService(IOrderRepo orderRepo, IProductRepo productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId, Guid userId, UserRole role)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);

            if (order == null)
                return null;

            if (role == UserRole.Customer && order.CustomerId != userId)
                throw new UnauthorizedAccessException("You can only view your own orders");

            return MapToResponseDto(order);
        }

        public async Task<List<OrderResponseDto>> GetCustomerOrdersAsync(Guid customerId)
        {
            var orders = await _orderRepo.GetOrdersByCustomerIdAsync(customerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return [.. orders.Select(MapToResponseDto)];
        }

        public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepo.GetAllOrdersAsync()
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return [.. orders.Select(MapToResponseDto)];
        }

        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto, Guid customerId)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new ArgumentException("Order must contain at least one item");

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in dto.Items)
            {
                var product = await _productRepo.GetProductByIdAsync(item.ProductId);

                if (product == null)
                    throw new ArgumentException($"Product {item.ProductId} not found");

                if (!product.IsActive)
                    throw new ArgumentException($"Product {product.Name} is not available");

                if (product.StockQuantity < item.Quantity)
                    throw new ArgumentException($"Not enough stock for {product.Name}");

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    PriceAtPurchase = product.Price
                };

                orderItems.Add(orderItem);
                totalAmount += orderItem.TotalPrice;

                product.StockQuantity -= item.Quantity;
                await _productRepo.UpdateProductAsync(product);
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                TotalAmount = totalAmount,
                Status = OrderStatus.Pending,
                ShippingAddress = dto.ShippingAddress,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow,
                OrderItems = orderItems
            };

            await _orderRepo.CreateOrderAsync(order);

            // Перезавантажуємо з Include
            order = await _orderRepo.GetOrderByIdAsync(order.Id);
            return MapToResponseDto(order!);
        }

        public async Task<OrderResponseDto> UpdateOrderStatusAsync(
            Guid orderId,
            UpdateOrderStatusDto dto,
            Guid userId,
            UserRole role)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);

            if (order == null)
                throw new ArgumentException("Order not found");

            if (role == UserRole.Customer)
                throw new UnauthorizedAccessException("Customers cannot update order status");

            if (role == UserRole.Seller)
            {
                var hasSellerProducts = order.OrderItems.Any(oi => oi.Product.SellerId == userId);
                if (!hasSellerProducts)
                    throw new UnauthorizedAccessException("You can only update orders containing your products");
            }

            order.Status = dto.Status;

            if (dto.Status == OrderStatus.Delivered)
                order.CompletedAt = DateTime.UtcNow;

            await _orderRepo.UpdateOrderAsync(order);

            order = await _orderRepo.GetOrderByIdAsync(orderId);
            return MapToResponseDto(order!);
        }

        public async Task DeleteOrderAsync(Guid orderId, Guid userId, UserRole role)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);

            if (order == null)
                throw new ArgumentException("Order not found");

            if (role == UserRole.Customer && order.CustomerId != userId)
                throw new UnauthorizedAccessException("You can only delete your own orders");

            if (role == UserRole.Seller)
                throw new UnauthorizedAccessException("Sellers cannot delete orders");

            if (order.Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be deleted");

            foreach (var item in order.OrderItems)
            {
                var product = await _productRepo.GetProductByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    await _productRepo.UpdateProductAsync(product);
                }
            }

            await _orderRepo.DeleteOrderAsync(order);
        }

        private static OrderResponseDto MapToResponseDto(Order order)
        {
            return new OrderResponseDto(
                order.Id,
                order.CustomerId,
                order.Customer.Email,
                order.TotalAmount,
                order.Status,
                order.ShippingAddress,
                order.Notes,
                order.CreatedAt,
                order.CompletedAt,
                order.OrderItems.Select(oi => new OrderItemResponseDto(
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Quantity,
                    oi.PriceAtPurchase,
                    oi.TotalPrice
                )).ToList()
            );
        }
    }
}
