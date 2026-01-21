using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Osp.Extensions;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Services;

namespace Osp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Get orders for the logged-in customer
        [HttpGet("customer")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerOrders()
        {
            var userId = User.GetUserId();
            var orders = await _orderService.GetCustomerOrdersAsync(userId);
            return Ok(orders);
        }

        // Get all orders - Only Admins can access
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // Get order by ID - Accessible by Admins, Sellers, and the Customer who placed the order
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var userId = User.GetUserId();
            var role = User.GetUserRole();

            var order = await _orderService.GetOrderByIdAsync(id, userId, role);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }

        // Create new order - Only Customers can create orders
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var userId = User.GetUserId();
            var order = await _orderService.CreateOrderAsync(dto, userId);
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        // Update order status - Admins and Sellers can update order status
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin,Seller")]
        public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
        {
            var userId = User.GetUserId();
            var role = User.GetUserRole();

            var order = await _orderService.UpdateOrderStatusAsync(id, dto, userId, role);
            return Ok(order);
        }

        // Delete order - Admins can delete any order, Customers can delete their own orders
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var userId = User.GetUserId();
            var role = User.GetUserRole();

            await _orderService.DeleteOrderAsync(id, userId, role);
            return NoContent();
        }
    }
}
