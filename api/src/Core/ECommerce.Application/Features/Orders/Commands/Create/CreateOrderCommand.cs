using ECommerce.Application.DTOs.Orders;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.Create;

public sealed record CreateOrderCommand(
    IReadOnlyList<CreateOrderItemDto> Items) : IRequest<OrderDto>;
