using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateStatus;

public sealed record UpdateOrderStatusCommand(
    Guid OrderId,
    OrderStatus Status) : IRequest<OrderDto>;
