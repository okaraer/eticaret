using ECommerce.Domain.Enums;

namespace ECommerce.Application.DTOs.Orders;

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);
