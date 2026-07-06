using ECommerce.Application.DTOs.Orders;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetAll;

public sealed record GetOrdersQuery() : IRequest<IReadOnlyList<OrderDto>>;
