namespace Osp.Models.DTO
{
    public record CreateOrderDto(
        List<OrderItemDto> Items,
        string ShippingAddress,
        string? Notes
    );

    public record OrderItemDto(
        Guid ProductId,
        int Quantity
    );

    public record OrderResponseDto(
        Guid Id,
        Guid CustomerId,
        string CustomerEmail,
        decimal TotalAmount,
        OrderStatus Status,
        string ShippingAddress,
        string? Notes,
        DateTime CreatedAt,
        DateTime? CompletedAt,
        List<OrderItemResponseDto> Items
    );

    public record OrderItemResponseDto(
        Guid ProductId,
        string ProductName,
        int Quantity,
        decimal PriceAtPurchase,
        decimal TotalPrice
    );

    public record UpdateOrderStatusDto(
        OrderStatus Status
    );
}
