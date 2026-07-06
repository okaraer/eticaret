namespace ECommerce.Application.DTOs.Orders;

public sealed record CreateOrderItemDto(
    Guid ProductId,
    int Quantity);
