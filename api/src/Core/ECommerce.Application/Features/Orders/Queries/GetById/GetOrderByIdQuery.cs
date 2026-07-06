using ECommerce.Application.DTOs.Orders;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetById;

public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto?>;
